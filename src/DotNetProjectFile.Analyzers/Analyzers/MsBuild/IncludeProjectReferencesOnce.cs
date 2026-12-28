using ProjectReference = DotNetProjectFile.MsBuild.ProjectReference;

namespace DotNetProjectFile.Analyzers.MsBuild;

/// <summary>Implements <see cref="Rule.IncludeProjectReferencesOnce"/>.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class IncludeProjectReferencesOnce() : MsBuildProjectFileAnalyzer(Rule.IncludeProjectReferencesOnce)
{
    /// <inheritdoc />
    public override ImmutableArray<AnalyzerType> ApplicableTo => ProjectFileTypes.ProjectFile;

    /// <inheritdoc />
    protected override void Register(ProjectFileAnalysisContext context)
    {
        var references = new Dictionary<Reference, ProjectReference>();

        foreach (var reference in context.File
            .Walk()
            .OfType<ProjectReference>()
            .Where(r => r.Include is { Length: > 0 }))
        {
            var key = Reference.New(context, reference);

            if (references.ContainsKey(key))
            {
                context.ReportDiagnostic(Descriptor, reference, reference.Include);
            }
            else
            {
                references[key] = reference;
            }
        }
    }

    private record struct Reference(IOFile File, string Condition)
    {
        public static Reference New(ProjectFileAnalysisContext context, ProjectReference r)
            => new(ResolveFile(context, r), Conditions.ToString(r));

        private static IOFile ResolveFile(ProjectFileAnalysisContext context, ProjectReference r)
        {
            var resolved = context.IO.Resolve(r.Include!, r.Project.Path);
            return System.IO.Path.IsPathRooted(resolved)
                ? IOFile.Parse(resolved)
                : context.File.Path.Directory.File(resolved);
        }
    }
}
