namespace DotNetProjectFile.Analyzers.MsBuild;

/// <summary>Implements <see cref="Rule.RemoveUnusedPackageVersions"/>.</summary>
/// <remarks>
/// This rule is triggered on the <see cref="AnalyzerType.SDK" /> only but
/// analyzes the <see cref="AnalyzerType.DirectoryPackagesProps" />. The reasoning
/// for this is, that it is by far the most conveniant way to ensure that we
/// have all (relevant) MS Build files at our disposal.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class RemoveUnusedPackageVersions() : MsBuildProjectFileAnalyzer(Rule.RemoveUnusedPackageVersions)
{
    /// <inheritdoc />
    public override ImmutableArray<AnalyzerType> ApplicableTo => ProjectFileTypes.SDK;

    /// <inheritdoc />
    protected override void Register(ProjectFileAnalysisContext context)
    {
        if (!context.ManagePackageVersionsCentrally
            || context.File.DirectoryPackagesProps is not { } packages) { return; }

        var usages = PackageUsages(context, packages);

        foreach (var version in packages.ItemGroups.Children<PackageVersion>(NotUsed))
        {
            context.ReportDiagnostic(Descriptor, version, version.IncludeOrUpdate);
        }

        bool NotUsed(PackageVersion package)
            => package.Include is { Length: > 0 }
            && !usages.Contains(package.Include);
    }

    private static HashSet<string> PackageUsages(ProjectFileAnalysisContext context, MsBuildProject packages)
    {
        var usages = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var pinTransitive = context.CentralPackageTransitivePinningEnabled
            || packages.Property<CentralPackageTransitivePinningEnabled>() is { Value: true };
        var lookup = new PackageVersionLookup();

        foreach (var text in context.Options.AdditionalFiles)
        {
            if (ProjectFiles.Global.MsBuildProject(text) is { } project)
            {
                foreach (var reference in project.ItemGroups.Children<PackageReference>(i => i.Include is { Length: > 0 }))
                {
                    usages.Add(reference.Include!);
                }

                if (pinTransitive)
                {
                    AddTransitiveUsages(project, usages, lookup);
                }
            }
        }
        return usages;
    }

    /// <summary>Adds transitive dependencies that are pinned by &lt;PackageVersion&gt; elements.</summary>
    private static void AddTransitiveUsages(
        MsBuildProject project,
        HashSet<string> usages,
        PackageVersionLookup lookup)
    {
        var tfm = project.TargetFrameworks;

        foreach (var reference in project
            .WalkBackward()
            .OfType<PackageReferenceBase>()
            .Where(r => r is not PackageVersion && r.IncludeOrUpdate is { Length: > 0 }))
        {
            foreach (var package in reference.ResolveCachedPackageDependencyTree(true, tfm, lookup))
            {
                usages.Add(package.Name);
            }
        }
    }
}
