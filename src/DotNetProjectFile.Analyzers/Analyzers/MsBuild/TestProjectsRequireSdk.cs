using DotNetProjectFile.NuGet;

namespace DotNetProjectFile.Analyzers.MsBuild;

[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class TestProjectsRequireSdk() : MsBuildProjectFileAnalyzer(
    Rule.TestProjectsRequireSdk,
    Rule.UsingMicrosoftNetTestSdkImpliesTestProject)
{
    /// <inheritdoc />
    public override ImmutableArray<AnalyzerType> ApplicableTo => ProjectFileTypes.ProjectFile;

    /// <inheritdoc />
    protected override void Register(ProjectFileAnalysisContext context)
    {
        var isTest = context.File.IsTestProject();
        var hasSdk = context.File
            .Walk().OfType<PackageReference>()
            .Any(Packages.Microsoft_NET_Test_Sdk.IsMatch);
        var hasTUnit = context.File
            .Walk().OfType<PackageReference>()
            .Any(r => Packages.TUnit.IsMatch(r) || Packages.TUnit_Engine.IsMatch(r));

        var hasSdkOrTUnit = hasSdk || hasTUnit;

        if (isTest && !hasSdkOrTUnit && !RunsWithoutSdk(context.Props))
        {
            context.ReportDiagnostic(Rule.TestProjectsRequireSdk, context.File);
        }
        else if (!isTest && hasSdkOrTUnit)
        {
            context.ReportDiagnostic(Rule.UsingMicrosoftNetTestSdkImpliesTestProject, context.File);
        }
    }

    /// <summary>Returns true if the tests run without the Microsoft.NET.Test.Sdk.</summary>
    /// <remarks>
    /// Microsoft.Testing.Platform does not use it. With the .NET 9 SDK and
    /// older, dotnet test does, unless it is set to use that platform as well.
    /// </remarks>
    [Pure]
    private static bool RunsWithoutSdk(MsBuildProps props)
        => props.IsTestingPlatformApplication is true
        && (props.TestingPlatformDotnetTestSupport is true || props.NETCoreSdkVersion >= SdkVersion.NET10);
}
