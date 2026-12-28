namespace Rules.MS_Build.Include_project_references_once;

public class Reports
{
    [Test]
    public void on_double_imports()
       => new IncludeProjectReferencesOnce()
       .ForProject("DoubleProjectReferences.cs")
       .HasIssues(
            Issue.WRN("Proj0014", @"Project './../../projects/EmptyNodes/EmptyNodes.csproj' is already referenced").WithSpan(11, 04, 11, 80));

    [Test]
    public void across_files_with_MSBuild_expression() => new IncludeProjectReferencesOnce()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <Import Project="Includes.targets" />
              <ItemGroup>
                <ProjectReference Include="../EmptyNodes/EmptyNodes.csproj" Condition="'$(IncludeMissing)' == 'true'" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("Includes.targets", """
            <Project>
              <ItemGroup>
                <ProjectReference Include="$(MSBuildProjectDirectory)/../EmptyNodes/EmptyNodes.csproj" Condition="'$(IncludeMissing)' == 'true'" />
              </ItemGroup>
            </Project>
            """)
        .HasIssue(Issue.WRN("Proj0014", @"Project '../EmptyNodes/EmptyNodes.csproj' is already referenced"));
}

public class Guards
{
    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project)
         => new IncludeProjectReferencesOnce()
        .ForProject(project)
        .HasNoIssues();
}
