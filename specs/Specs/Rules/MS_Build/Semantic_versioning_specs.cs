namespace Rules.MS_Build.Semantic_versioning_specs;

public class Reports
{
    [Test]
    [Arguments("12")]
    [Arguments("3.1415")]
    [Arguments("1.2.3.4")]
    public void non_semantic_version(string version) => new VersionShouldBeSemVerCompliant()
        .ForInlineCsproj($"""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <Version>{version}</Version>
          </PropertyGroup>

        </Project>
        """)
        .HasIssue(
            Issue.WRN("Proj0253", $"Version '{version}' does not comply with Semantic Versioning"));


    [Test]
    [Arguments("1.2.3.4")]
    [Arguments("1.1.0-rc.1")]
    [Arguments("1.1.0+e471d15")]
    [Arguments("1.1.0-rc.1+e471d15")]
    public void non_semantic_version_prefix(string version) => new VersionPrefixShouldBeSemVerCompliant()
       .ForInlineCsproj($"""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <VersionPrefix>{version}</VersionPrefix>
          </PropertyGroup>

        </Project>
        """)
       .HasIssue(
           Issue.WRN("Proj0254", $"VersionPrefix '{version}' does not comply with Semantic Versioning"));
}

public class Guards
{
    [Test]
    [Arguments("1.0.0")]
    [Arguments("3.14.1596")]
    [Arguments("1.1.0-rc.1+e471d15")]
    public void semantic_version(string version) => new VersionShouldBeSemVerCompliant()
        .ForInlineCsproj($"""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <Version>{version}</Version>
          </PropertyGroup>

        </Project>
        """)
        .HasNoIssues();


    [Test]
    public void semantic_version_prefix() => new VersionPrefixShouldBeSemVerCompliant()
       .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <VersionPrefix>1.2.3</VersionPrefix>
          </PropertyGroup>

        </Project>
        """)
       .HasNoIssues();

    [Test]
    public void version_containing_variable() => new VersionShouldBeSemVerCompliant()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <BuildalyzerVersion>8.0.0</BuildalyzerVersion>
            <Version>$(BuildalyzerVersion)</Version>
          </PropertyGroup>

        </Project>
        """)
        .HasNoIssues();

    [Test]
    public void version_prefix_containing_variable() => new VersionPrefixShouldBeSemVerCompliant()
       .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <BuildalyzerVersion>8.0.0</BuildalyzerVersion>
            <VersionPrefix>$(BuildalyzerVersion)</VersionPrefix>
          </PropertyGroup>

        </Project>
        """)
       .HasNoIssues();
}
