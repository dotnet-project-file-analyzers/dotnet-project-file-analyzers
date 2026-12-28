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

            if (context.IO.Files(include, node.Project.Path) is not { } matches)
            {
                // Unresolvable MSBuild expression: do not report Proj0033 / Proj0051.
                continue;
            }

            if (matches.FirstOrNone() is { Exists: true } existing)
            {
                var resolved = context.IO.Resolve(include, node.Project.Path);
                if (IOPath.CaseCompare(existing, IOFile.Parse(resolved)) is { } casing)
                {
                    context.ReportDiagnostic(Rule.ProjectReferenceMustBeCaseConsistent, node, include, casing);
                }
            }
            else
            {
                context.ReportDiagnostic(Rule.ProjectReferenceIncludeShouldExist, node, include);
            }
        }
    }
}
