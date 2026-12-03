namespace Rules.MS_Build.Language_version_should_be_explicit_version_number;

public class Reports
{
    [Test]
    public void on_missing() => new LanguageVersionShouldBeExplicitVersionNumber()
       .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>

            </Project>
       """)
        .HasIssues(Issue.WRN("Proj0048", "Define <LangVersion> with an explicit version number").WithSpan(0, 0, 0, 32));

    [Test]
    [Arguments("", 31)]
    [Arguments("latest", 37)]
    [Arguments("Latest", 37)]
    [Arguments("latestMajor", 42)]
    [Arguments("LatestMajor", 42)]
    [Arguments("default", 38)]
    [Arguments("Default", 38)]
    [Arguments("preview", 38)]
    [Arguments("Preview", 38)]
    public void on_illegal(string langVersion, int endPos) => new LanguageVersionShouldBeExplicitVersionNumber()
       .ForInlineCsproj($"""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <LangVersion>{langVersion}</LangVersion>
          </PropertyGroup>

        </Project>
        """)
        .HasIssues(Issue.WRN("Proj0048", "Define <LangVersion> with an explicit version number").WithSpan(4, 04, 4, endPos));
}

public class Guards
{
    [Test]
    [Arguments("13")]
    [Arguments("13.0")]
    [Arguments("14")]
    public void with_version(string langVersion) => new LanguageVersionShouldBeExplicitVersionNumber()
       .ForInlineCsproj($"""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <LangVersion>{langVersion}</LangVersion>
          </PropertyGroup>

        </Project>
        """)
        .HasNoIssues();

    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project) => new LanguageVersionShouldBeExplicitVersionNumber()
        .ForProject(project)
        .HasNoIssues();
}
