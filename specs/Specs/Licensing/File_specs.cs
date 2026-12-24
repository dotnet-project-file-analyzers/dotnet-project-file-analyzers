using DotNetProjectFile.Licensing;
using DotNetProjectFile.MsBuild;
using DotNetProjectFile.NuGet;

namespace Licensing.File_specs;

public class Can_be_determined
{
    [Test]
    [Arguments("Ardalis.ApiEndpoints", "4.1.0", "MIT")]
    [Arguments("Fractions", "7.3.0", "BSD-2-Clause")]
    [Arguments("J2N", "2.1.0", "Apache-2.0")]
    public void For(string packageId, string version, string expectedLicense)
    {
        var analyzer = new Analyzer();
        analyzer.ForInlineCsproj(@$"
            <Project Sdk=""Microsoft.NET.Sdk"">

              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include=""{packageId}"" Version=""{version}"" />
              </ItemGroup>

            </Project>
        ")
        .HasNoIssues();

        analyzer.Detected[packageId].Should().Be(Licenses.FromExpression(expectedLicense));
    }

    [DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
    private sealed class Analyzer() : MsBuildProjectFileAnalyzer(new("XXX", "XXX", "XXX", "XXX", DiagnosticSeverity.Warning, true))
    {
        public Dictionary<string, LicenseExpression> Detected { get; } = [with(StringComparer.OrdinalIgnoreCase)];

        protected override void Register(ProjectFileAnalysisContext context)
        {
            foreach (var reference in context.File.ItemGroups
                .Children<PackageReferenceBase>()
                .ToArray())
            {
                if (PackageCache.GetPackage(reference.IncludeOrUpdate, reference.Version) is { } pkg)
                {
                    Detected[pkg.Name] = pkg.License;
                }
            }
        }
    }
}

public class Can_not_be_determined
{
    [Test]
    [Arguments("MIT", "6oH4uPyx6N+SGpjv3f37ng")]
    [Arguments("Apache-2.0", "wnT4A3LZDAEpNzcPDh8VCA")]
    public void Custom_license_snapshots(string baseLicense, string expectedHash)
    {
        var baseText = (Licenses.FromExpression(baseLicense) as SingleLicense)?.SpdxInfo?.LicenseTexts.FirstOrDefault() ?? string.Empty;
        var resolved = CustomLicense.Create(baseText);
        resolved.Hash.Should().Be(expectedHash);
    }
}
