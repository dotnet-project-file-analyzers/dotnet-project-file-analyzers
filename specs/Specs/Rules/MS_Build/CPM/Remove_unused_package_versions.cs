namespace Rules.MS_Build.CPM.Remove_unused_package_versions;

public class Reports
{
    [Test]
    public void project_with_unused_package_versions() => new RemoveUnusedPackageVersions()
        .ForSdkProject("CPMWithUnusedPackageVersions")
        .HasIssues(
            Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'Newtonsoft.Json'" /*.*/).WithSpan(09, 04, 09, 65),
            Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'Serilog'" /*.........*/).WithSpan(11, 04, 11, 56),
            Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'System.Memory'" /*...*/).WithSpan(12, 04, 12, 62));

    [Test]
    public void transitive_package_versions_without_transitive_pinning() => Setup.PinnedTransitive(enabled: false)
        .HasIssues(
            Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'Serilog'"),
            Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'System.Memory'"));

    [Test]
    public void transitive_package_versions_of_other_target_frameworks()
        => Setup.PinnedTransitive(enabled: true, targetFramework: "net10.0")
        .HasIssues(
            Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'Serilog'"),
            Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'System.Memory'"));
}

public class Guards
{
    [Test]
    public void Projects_with_CPM_file() => new RemoveUnusedPackageVersions()
       .ForProject("UseCPM.cs")
       .HasNoIssues();

    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_explicitly_without_CPM(string project) => new RemoveUnusedPackageVersions()
        .ForProject(project)
        .HasNoIssues();

    [Test]
    public void transitive_package_versions_with_transitive_pinning() => Setup.PinnedTransitive(enabled: true)
        .HasIssue(Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'Serilog'"));

    [Test]
    public void transitive_package_versions_with_pinning_via_build_property()
        => Setup.PinnedTransitive(enabled: true, viaBuildProperty: true)
        .HasIssue(Issue.WRN("Proj0810", "Remove unused <PackageVersion> 'Serilog'"));
}

file static class Setup
{
    public static InlineProjectAnalyzerVerifyContextBuilder PinnedTransitive(
        bool enabled,
        string targetFramework = "netstandard2.0",
        bool viaBuildProperty = false)
    {
        var pinning = enabled.ToString().ToLowerInvariant();
        var builder = new RemoveUnusedPackageVersions()
            .ForInlineSdkProject()
            .WithFile("Directory.Packages.props", $$"""
                <Project>
                  <PropertyGroup>
                    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
                    {{(viaBuildProperty ? string.Empty : $"<CentralPackageTransitivePinningEnabled>{pinning}</CentralPackageTransitivePinningEnabled>")}}
                  </PropertyGroup>
                  <ItemGroup>
                    <PackageVersion Include="Qowaiv" Version="8.0.0" />
                    <PackageVersion Include="Serilog" Version="4.2.0" />
                    <PackageVersion Include="System.Memory" Version="4.6.3" />
                  </ItemGroup>
                </Project>
                """)
            .WithFile("inline.csproj", $$"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>{{targetFramework}}</TargetFramework>
                  </PropertyGroup>
                  <ItemGroup>
                    <PackageReference Include="Qowaiv" />
                  </ItemGroup>
                </Project>
                """);

        return viaBuildProperty
            ? builder.WithBuildProperty("CentralPackageTransitivePinningEnabled", pinning)
            : builder;
    }
}
