using System.IO;

namespace DotNetProjectFile.MsBuild;

/// <summary>Resolves path-derivable reserved MSBuild properties.</summary>
/// <remarks>
/// <c>MSBuildThisFile*</c> resolves against the file containing the expression;
/// <c>MSBuildProject*</c> resolves against the project being analyzed.
/// </remarks>
internal static class ReservedMsBuildProperties
{
    private static readonly Dictionary<string, Func<IOFile, IOFile, string?>> Values = new(StringComparer.OrdinalIgnoreCase)
    {
        // Declaring file (where the path expression is written).
        ["MSBuildThisFile"] = static (declaring, _) => FileValue(declaring, static f => f.Name),
        ["MSBuildThisFileDirectory"] = static (declaring, _) => FileValue(declaring, DirectoryWithSeparator),
        ["MSBuildThisFileDirectoryNoRoot"] = static (declaring, _) => FileValue(declaring, DirectoryNoRootWithSeparator),
        ["MSBuildThisFileExtension"] = static (declaring, _) => FileValue(declaring, static f => f.Extension),
        ["MSBuildThisFileFullPath"] = static (declaring, _) => FileValue(declaring, static f => f.ToString()),
        ["MSBuildThisFileName"] = static (declaring, _) => FileValue(declaring, static f => f.NameWithoutExtension),

        // Entry project (the file being analyzed).
        ["MSBuildProjectFile"] = static (_, entry) => FileValue(entry, static f => f.Name),
        ["MSBuildProjectDirectory"] = static (_, entry) => DirectoryWithoutSeparator(entry),
        ["MSBuildProjectDirectoryNoRoot"] = static (_, entry) => DirectoryNoRootWithoutSeparator(entry),
        ["MSBuildProjectExtension"] = static (_, entry) => FileValue(entry, static f => f.Extension),
        ["MSBuildProjectFullPath"] = static (_, entry) => FileValue(entry, static f => f.ToString()),
        ["MSBuildProjectName"] = static (_, entry) => FileValue(entry, static f => f.NameWithoutExtension),
    };

    /// <summary>Gets the value of a reserved property, or <see langword="null"/> when unknown.</summary>
    [Pure]
    public static string? Lookup(string name, IOFile declaringFile, IOFile entryFile)
        => Values.TryGetValue(name, out var resolve)
            ? resolve(declaringFile, entryFile)
            : null;

    [Pure]
    private static string? FileValue(IOFile file, Func<IOFile, string> getter)
        => file.HasValue ? getter(file) : null;

    [Pure]
    private static string DirectoryWithSeparator(IOFile file)
        => DirectoryWithoutSeparator(file) + IOPath.Separator;

    [Pure]
    private static string DirectoryWithoutSeparator(IOFile file)
        => file.HasValue ? file.Directory.ToString() : string.Empty;

    [Pure]
    private static string DirectoryNoRootWithSeparator(IOFile file)
    {
        var noRoot = DirectoryNoRootWithoutSeparator(file);
        return noRoot.Length == 0 ? string.Empty : noRoot + IOPath.Separator;
    }

    [Pure]
    private static string DirectoryNoRootWithoutSeparator(IOFile file)
    {
        if (!file.HasValue) return string.Empty;
        var directory = file.Directory.ToString();
        var root = Path.GetPathRoot(directory);
        return string.IsNullOrEmpty(root)
            ? directory
            : directory[root!.Length..].TrimStart('/', '\\');
    }
}
