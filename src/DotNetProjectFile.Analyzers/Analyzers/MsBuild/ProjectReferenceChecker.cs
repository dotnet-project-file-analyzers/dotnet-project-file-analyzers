namespace DotNetProjectFile.Analyzers.MsBuild;

/// <summary>
/// Implments <see cref="Rule.ProjectReferenceIncludeShouldExist"/>
/// and <see cref="Rule.ProjectReferenceMustBeCaseConsistent"/>
/// .</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class ProjectReferenceChecker() : MsBuildProjectFileAnalyzer(
    Rule.ProjectReferenceIncludeShouldExist,
    Rule.ProjectReferenceMustBeCaseConsistent)
{
    /// <inheritdoc />
    public override bool DisableOnFailingImport => false;

    /// <inheritdoc />
    public override ImmutableArray<AnalyzerType> ApplicableTo => ProjectFileTypes.ProjectFile;

    /// <inheritdoc />
    protected override void Register(ProjectFileAnalysisContext context)
    {
        foreach (var node in context.File.Walk().OfType<ProjectReference>())
        {
            var include = node.Include ?? string.Empty;

            if (include is not { Length: > 0 })
            {
                context.ReportDiagnostic(Rule.ProjectReferenceIncludeShouldExist, node, include);
                continue;
            }

            // Unresolvable MSBuild expressions have no paths: do not report Proj0033 / Proj0051.
            var paths = context.IO.Paths(include, node.Project.Path);

            foreach (var path in paths)
            {
                Check(context, node, paths.Count is 1 ? include : path, path);
            }
        }
    }

    private static void Check(ProjectFileAnalysisContext context, ProjectReference node, string include, string path)
    {
        if (context.File.Path.Directory.Files(path) is not { } matches) return;

        if (matches.FirstOrNone() is not { Exists: true } existing)
        {
            context.ReportDiagnostic(Rule.ProjectReferenceIncludeShouldExist, node, include);
        }
        else if (!HasWildcard(path) && IOPath.CaseCompare(existing, IOFile.Parse(path)) is { } casing)
        {
            context.ReportDiagnostic(Rule.ProjectReferenceMustBeCaseConsistent, node, include, casing);
        }
    }

    private static bool HasWildcard(string path)
        => path.Contains('?') || path.Contains('*');
}
