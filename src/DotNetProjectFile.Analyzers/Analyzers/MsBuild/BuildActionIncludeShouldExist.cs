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

                foreach (var path in paths.Where(p => root.Files(p)?.Any() is false))
                {
                    var missing = paths.Count is 1 ? include : path;
                    context.ReportDiagnostic(Descriptor, node, missing, node.LocalName, Ending(missing));
                }
            }
        }
    }

    private static string Ending(string include)
        => include.Contains('?') || include.Contains('*')
            ? "match any files"
            : "exist";
}
