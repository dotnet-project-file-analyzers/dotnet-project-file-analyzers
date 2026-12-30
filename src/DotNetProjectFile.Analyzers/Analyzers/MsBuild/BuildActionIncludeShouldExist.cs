namespace DotNetProjectFile.Analyzers.MsBuild;

/// <summary>Implements <see cref="Rule.BuildActionIncludeShouldExist"/>.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class BuildActionIncludeShouldExist() : MsBuildProjectFileAnalyzer(Rule.BuildActionIncludeShouldExist)
{
    /// <inheritdoc />
    public override bool DisableOnFailingImport => false;

    /// <inheritdoc />
    public override ImmutableArray<AnalyzerType> ApplicableTo => ProjectFileTypes.ProjectFile;

    /// <inheritdoc />
    protected override void Register(ProjectFileAnalysisContext context)
    {
        var root = context.File.Path.Directory;

        foreach (var node in context.File.Walk().OfType<BuildAction>())
        {
            foreach (var include in node.Include)
            {
                var paths = context.IO.Paths(include, node.Project.Path);

                foreach (var path in paths.Where(p => root.Files(p)?.Any() is false && !IsBuildOutput(p, context)))
                {
                    var missing = paths.Count is 1 ? include : path;
                    context.ReportDiagnostic(Descriptor, node, missing, node.LocalName, Ending(missing));
                }
            }
        }
    }

    /// <summary>Returns true if the path refers to the output of a build.</summary>
    /// <remarks>
    /// Files in the output path, or in a bin or obj directory only exist once
    /// the project has been built. The bin and obj directories are checked by
    /// name, as they can also be the output of another project. Directories that
    /// contain the project itself are not considered.
    /// </remarks>
    [Pure]
    private static bool IsBuildOutput(string path, ProjectFileAnalysisContext context)
    {
        var root = context.File.Path.Directory;
        var output = Combine(root, context.IO.Resolve("$(OutputPath)", context.File.Path));

        return Combine(root, path)
            .AncestorsAndSelf()
            .Except(root.AncestorsAndSelf())
            .Any(d => d.Equals(output) || d.Name.IsMatch("bin") || d.Name.IsMatch("obj"));
    }

    [Pure]
    private static IODirectory Combine(IODirectory root, string path)
        => IOPath.IsFullyQualified(path)
            ? IODirectory.Parse(path)
            : root.SubDirectory(path);

    private static string Ending(string include)
        => include.Contains('?') || include.Contains('*')
            ? "match any files"
            : "exist";
}
