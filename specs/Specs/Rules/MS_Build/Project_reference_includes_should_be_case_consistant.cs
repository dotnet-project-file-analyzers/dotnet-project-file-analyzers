namespace Rules.MS_Build.Project_reference_includes_should_be_case_consistant;

#if Is_Windows
public class Reports
{
    [Test]
    public void case_mismatch() => new ProjectReferenceChecker()
        .ForProject("ProjectReferenceDifferentCasing.cs")
        .HasIssue(Issue
            .WRN("Proj0051", "The casing of './foo.csproj' of differs from the file 'FOO.csproj' on disk")
            .WithSpan(07, 04, 07, 47));

    [Test]
    public void case_mismatch_of_multiple_projects() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="First/First.csproj;second/Second.csproj" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("First/First.csproj", "<Project />")
        .WithFile("Second/Second.csproj", "<Project />")
        .HasIssue(Issue.WRN("Proj0051", "The casing of 'second/Second.csproj' of differs from the file 'Second/Second.csproj' on disk"));
}
#endif

public class Guards
{
    [Test]
    public void wildcards() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="libs/**/*.csproj" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("libs/First/First.csproj", "<Project />")
        .HasNoIssues();

    [Test]
    [Arguments("CompliantCSharp.cs")]
    public void Projects_with_analyzers(string project) => new ProjectReferenceChecker()
        .ForProject(project)
        .HasNoIssues();
}
