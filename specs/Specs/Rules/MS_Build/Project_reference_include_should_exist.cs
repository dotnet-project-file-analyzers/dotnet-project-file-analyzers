namespace Rules.MS_Build.Project_reference_include_should_exist;

public class Reports
{
    [Test]
    public void empty_includes() => new ProjectReferenceChecker()
        .ForProject("ProjectReferenceMissingInclude.cs")
        .HasIssue(Issue
            .WRN("Proj0033", "The Include './foo.csproj' of <ProjectReference> does not exist")
            .WithSpan(07, 04, 07, 47));

    [Test]
    public void resolvable_expression_pointing_to_missing_project() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="$(MSBuildThisFileDirectory)Missing.csproj" Condition="'$(IncludeMissing)' == 'true'" />
              </ItemGroup>
            </Project>
            """)
        .HasIssue(Issue.WRN("Proj0033", "The Include '$(MSBuildThisFileDirectory)Missing.csproj' of <ProjectReference> does not exist"));

    [Test]
    public void compiler_visible_property_pointing_to_missing_project() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="$(ProjectsRoot)Missing.csproj" Condition="'$(IncludeMissing)' == 'true'" />
              </ItemGroup>
            </Project>
            """)
        .WithBuildProperty("ProjectsRoot", string.Empty)
        .HasIssue(Issue.WRN("Proj0033", "The Include '$(ProjectsRoot)Missing.csproj' of <ProjectReference> does not exist"));

    [Test]
    public void unconditionally_defined_property_pointing_to_missing_project() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
                <ProjectsRoot>$(MSBuildThisFileDirectory)</ProjectsRoot>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="$(ProjectsRoot)Missing.csproj" Condition="'$(IncludeMissing)' == 'true'" />
              </ItemGroup>
            </Project>
            """)
        .HasIssue(Issue.WRN("Proj0033", "The Include '$(ProjectsRoot)Missing.csproj' of <ProjectReference> does not exist"));

    [Test]
    public void missing_project_of_multiple_projects() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="First/First.csproj;Missing.csproj" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("First/First.csproj", "<Project />")
        .HasIssue(Issue.WRN("Proj0033", "The Include 'Missing.csproj' of <ProjectReference> does not exist"));

    [Test]
    public void MSBuildProjectDirectory_in_imported_targets() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <Import Project="Props/Includes.targets" />
            </Project>
            """)
        .WithFile("Props/Includes.targets", """
            <Project>
              <ItemGroup>
                <ProjectReference Include="$(MSBuildThisFileDirectory)Missing.csproj" />
                <ProjectReference Include="$(MSBuildProjectDirectory)/Missing.csproj" Condition="'$(IncludeMissing)' == 'true'" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("Props/Missing.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
            </Project>
            """)
        .HasIssue(Issue.WRN("Proj0033", "The Include '$(MSBuildProjectDirectory)/Missing.csproj' of <ProjectReference> does not exist"));
}

public class Guards
{
    [Test]
    public void resolvable_expressions_in_imported_targets() => new ProjectReferenceChecker()
        .ForProject("ProjectReferenceWithMsBuildProperty.cs")
        .HasNoIssues();

    [Test]
    public void property_defined_in_imported_targets() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <Import Project="Props/Includes.targets" />
            </Project>
            """)
        .WithFile("Props/Includes.targets", """
            <Project>
              <PropertyGroup>
                <ExistingProject>$(MSBuildThisFileDirectory)Missing.csproj</ExistingProject>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="$(ExistingProject)" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("Props/Missing.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
            </Project>
            """)
        .HasNoIssues();

    [Test]
    public void property_defined_in_other_directory() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <Import Project="Props/Paths.props" />
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="$(PropsRoot)Existing.csproj" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("Props/Paths.props", """
            <Project>
              <PropertyGroup>
                <PropsRoot>$(MSBuildThisFileDirectory)</PropsRoot>
              </PropertyGroup>
            </Project>
            """)
        .WithFile("Props/Existing.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
            </Project>
            """)
        .HasNoIssues();

    [Test]
    public void multiple_projects() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="First/First.csproj;Second/Second.csproj" />
              </ItemGroup>
            </Project>
            """)
        .WithFile("First/First.csproj", "<Project />")
        .WithFile("Second/Second.csproj", "<Project />")
        .HasNoIssues();

    [Test]
    public void unresolvable_expression() => new ProjectReferenceChecker()
        .ForInlineCsproj("""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
              </PropertyGroup>
              <ItemGroup>
                <ProjectReference Include="$(UnknownProperty)Missing.csproj" Condition="'$(IncludeMissing)' == 'true'" />
              </ItemGroup>
            </Project>
            """)
        .HasNoIssues();

    [Test]
    public void Projects_with_analyzers() => new ProjectReferenceChecker()
        .ForProject("CompliantCSharp.cs")
        .HasNoIssues();
}
