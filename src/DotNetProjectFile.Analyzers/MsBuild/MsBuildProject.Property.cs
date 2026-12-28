using DotNetProjectFile.Navigation;

namespace DotNetProjectFile.MsBuild;

public sealed partial class MsBuildProject
{
    /// <summary>Gets the target framework(s) for the MSBuild project.</summary>
    /// <remarks>
    /// <see cref="MsBuild.TargetFrameworks"/> prevails over
    /// <see cref="TargetFramework"/>.
    /// </remarks>
    public IReadOnlyCollection<string> TargetFrameworks => this switch
    {
        _ when Property<TargetFrameworks>()?.Value is { Count: > 0 } many => many,
        _ when Property<TargetFramework>()?.Value is { Length: > 0 } single => [single],
        _ => [],
    };

    public bool IsPackable()
        => isPackable
        ??= Property<IsPackable>()?.Value
        ?? MsBuildDefaults.IsPackable;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private bool? isPackable;

    public bool IsPublishable()
        => Property<IsPublishable>()?.Value ?? MsBuildDefaults.IsPublishable;

    public bool IsTestProject()
        => Property<IsTestProject>()?.Value ?? MsBuildDefaults.IsTestProject;

    // Checks for exact match "Aspire.AppHost.Sdk" (no version)
    // and "Aspire.AppHost.Sdk/version" format.
    public bool IsAspireProject()
        => Sdk.IsMatchStart("Aspire.AppHost.Sdk");

    public bool? NuGetAuditEnabled()
        => Property<NuGetAudit>()?.Value ?? MsBuildDefaults.NuGetAudit;

    public bool PackageValidationEnabled()
        => Property<EnablePackageValidation>()?.Value ?? MsBuildDefaults.EnablePackageValidation;

    public bool PackagesRestoredWithLockFile()
        => Property<RestorePackagesWithLockFile>()?.Value ?? MsBuildDefaults.RestorePackagesWithLockFile;

    public OutputType.Kind GetOutputType()
        => Property<OutputType>()?.Value
        ?? Sdk switch
        {
            "Microsoft.NET.Sdk.Web" => OutputType.Kind.Exe,
            _ => OutputType.Kind.Library,
        };

    public IEnumerable<TNode> Properties<TNode>() where TNode : Node => this
        .SelfAndDirectoryProps()
        .Select(p => Read<TNode>(p, new(p.Path)))
        .OfType<TNode>();

    public TNode? Property<TNode>() where TNode : Node => this
        .Properties<TNode>()
        .FirstOrDefault();

    /// <remarks>
    /// Walk in reversed order trough the nodes.
    /// Skip ItemGroups and Target as they can not contain properties.
    /// </remarks>
    private static TNode? Read<TNode>(Node node, ProjectTrace trace) where TNode : Node
    {
        if (node is TNode typed)
        {
            return typed;
        }
        else if (node is Import import
            && import.Value is { } imported
            && !trace.Contains(imported.Path)
            && Read<TNode>(imported, trace.Append(imported.Path)) is TNode value)
        {
            return value;
        }
        else if (node is not ItemGroup and not Target)
        {
            for (var i = node.Children.Count - 1; i >= 0; i--)
            {
                if (Read<TNode>(node.Children[i], trace) is TNode child)
                {
                    return child;
                }
            }
        }
        return null;
    }
}
