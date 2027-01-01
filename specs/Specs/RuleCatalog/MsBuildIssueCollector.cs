using DotNetProjectFile.RuleCatalog;
using NuGet.Versioning;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Resources;
using System.Text.RegularExpressions;
using System.Threading;
namespace RuleCatalog;

/// <summary>Collects the MSB* diagnostics that MSBuild can report during a build.</summary>
/// <remarks>
/// MSBuild does not ship analyzers, so they are resolved from the string
/// resources of the MSBuild assemblies in the .NET SDK.
/// </remarks>
internal static class MsBuildIssueCollector
{
    public const string PackageId = "Microsoft.Build";

    private static readonly Uri DocumentationToc = new("https://learn.microsoft.com/en-us/visualstudio/msbuild/toc.json");

    private static readonly Regex Message = new(
        @"^MSB(?<id>[0-9]{4}):\s*(?<message>.*)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromMilliseconds(100));

    /// <summary>Collects the MSB* issues from the MSBuild assemblies of the newest installed SDK.</summary>
    public static async Task<NugetPackage> Collect(CancellationToken cancellation = default)
    {
        var sdk = SdkDirectory();
        var version = NuGetVersion.Parse(FileVersionInfo.GetVersionInfo(Path.Combine(sdk.FullName, "Microsoft.Build.dll")).FileVersion!);
        var messages = Messages(sdk);
        var documented = await Documented(cancellation);

        return new()
        {
            Id = PackageId,
            Version = version,
            Rules =
            [
                .. messages
                    .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                    .Select(pair => ToInfo(pair.Key, pair.Value, documented.Contains(pair.Key), version)),
            ],
        };
    }

    private static DiagnosticInfo ToInfo(string number, string message, bool documented, NuGetVersion version) => new()
    {
        Id = new DotNetProjectFile.RuleCatalog.DiagnosticId($"MSB{number}"),
        Title = message,
        HelpLinkUri = documented
            ? $"https://learn.microsoft.com/en-us/visualstudio/msbuild/errors/msb{number}"
            : null,
        CustomTags = ["MSBuild"],
        Languages = [],
        DefaultSeverity = DiagnosticSeverity.Error,
        First = version,
        Version = version,
    };
    private static DirectoryInfo SdkDirectory()
    {
        var runtime = new DirectoryInfo(Path.GetDirectoryName(typeof(object).Assembly.Location)!);
        var root = runtime.Parent?.Parent?.Parent
            ?? throw new DirectoryNotFoundException("Could not locate the .NET root directory.");

        return new DirectoryInfo(Path.Combine(root.FullName, "sdk"))
            .EnumerateDirectories()
            .Where(dir => File.Exists(Path.Combine(dir.FullName, "Microsoft.Build.dll")))
            .OrderByDescending(dir => NuGetVersion.TryParse(dir.Name, out var version) ? version : null)
            .FirstOrDefault()
            ?? throw new DirectoryNotFoundException("Could not locate a .NET SDK with MSBuild assemblies.");
    }

    private static Dictionary<string, string> Messages(DirectoryInfo sdk)
    {
        var messages = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var dll in sdk.EnumerateFiles("*.dll").OrderBy(f => f.Name, StringComparer.Ordinal))
        {
            try
            {
                ReadMessages(dll, messages);
            }
            catch (Exception x) when (x is BadImageFormatException or IOException or UnauthorizedAccessException)
            {
                // Not a readable managed assembly.
            }
        }
        return messages;
    }

    private static void ReadMessages(FileInfo dll, Dictionary<string, string> messages)
    {
        using var stream = dll.OpenRead();
        using var pe = new PEReader(stream);
        if (!pe.HasMetadata || pe.PEHeaders.CorHeader is not { } header)
            return;

        var metadata = pe.GetMetadataReader();

        foreach (var handle in metadata.ManifestResources)
        {
            var resource = metadata.GetManifestResource(handle);
            if (!resource.Implementation.IsNil)
                continue;

            var rva = checked(header.ResourcesDirectory.RelativeVirtualAddress + (int)resource.Offset);
            try
            {
                ReadResource(pe.GetSectionData(rva), messages);
            }
            catch (ArgumentException)
            {
                // Not a .resources file.
            }
        }
    }

    private static void ReadResource(PEMemoryBlock block, Dictionary<string, string> messages)
    {
        var data = block.GetContent(0, block.Length);
        if (data.Length < 4)
            return;

        var length = BitConverter.ToInt32(data.AsSpan());
        if (length is <= 0 || length > data.Length - 4)
            return;

        using var stream = new MemoryStream(data.ToArray(), 4, length);
        using var reader = new ResourceReader(stream);

        foreach (DictionaryEntry entry in reader)
        {
            if (entry.Value is not string value)
                continue;

            var match = Message.Match(value);
            if (match.Success)
                messages.TryAdd(match.Groups["id"].Value, match.Groups["message"].Value.Trim());
        }
    }

    private static async ValueTask<HashSet<string>> Documented(CancellationToken cancellation)
    {
        try
        {
            using var client = new HttpClient();
            var toc = await client.GetStringAsync(DocumentationToc, cancellation);

            return
            [
                .. Regex.Matches(toc, @"errors/msb(?<id>[0-9]{4})", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(5))
                    .Select(m => m.Groups["id"].Value),
            ];
        }
        catch (Exception x) when (x is HttpRequestException or TaskCanceledException)
        {
            return [];
        }
    }
}
