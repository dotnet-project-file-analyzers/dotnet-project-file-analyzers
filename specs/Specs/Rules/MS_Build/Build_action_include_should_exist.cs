using System.IO;

namespace Rules.MS_Build.Build_action_include_should_exist;

public class Reports
{
    [Test]
    public void empty_includes() => new BuildActionIncludeShouldExist()
        .ForProject("EmptyInclude.cs")
        .HasIssues(
            Issue.WRN("Proj0022", "The Include '*.txt' of <None> does not match any files" /*..........*/).WithSpan(08, 04, 08, 28),
            Issue.WRN("Proj0022", "The Include 'DoesNotExist.cs' of <None> does not exist" /*..........*/).WithSpan(09, 04, 09, 38),
            Issue.WRN("Proj0022", "The Include '*.vbproj' of <Content> does not match any files" /*....*/).WithSpan(10, 04, 10, 43),
            Issue.WRN("Proj0022", "The Include '**/*.bin' of <EmbeddedResource> does not match any files").WithSpan(11, 04, 11, 43),
            Issue.WRN("Proj0022", "The Include '*.unknown' of <AdditionalFiles> does not match any files").WithSpan(12, 04, 12, 43)
        );

    [Test]
    public void empty_includes_config_files() => new BuildActionIncludeShouldExist()
        .ForProject("ConfigFilesExistence.cs")
        .HasIssues(
            Issue.WRN("Proj0022", "The Include 'missing.editor' of <EditorConfgFiles> does not exist" /*....*/).WithSpan(12, 04, 12, 49),
            Issue.WRN("Proj0022", "The Include 'missing.config' of <GlobalAnalyzerConfigFiles> does not exist").WithSpan(13, 04, 13, 58)
        );

    [Test]
    public void non_existing_page() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">

            <PropertyGroup>
              <TargetFramework>net11.0</TargetFramework>
              <EnableDefaultPageItems>false</EnableDefaultPageItems>
            </PropertyGroup>

            <ItemGroup>
              <Page Include="MainWindow.xaml" />
            </ItemGroup>

          </Project>
          """)
        .HasIssue(Issue.WRN("Proj0022", "The Include 'MainWindow.xaml' of <Page> does not exist").WithSpan(8, 04, 8, 38));

    [Test]
    public void resolvable_expression_pointing_to_missing_file() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(MSBuildThisFileDirectory)Missing.txt" Condition="'$(IncludeMissing)' == 'true'" />
             </ItemGroup>
           </Project>
           """)
        .HasIssue(Issue.WRN("Proj0022", "The Include '$(MSBuildThisFileDirectory)Missing.txt' of <None> does not exist"));

    [Test]
    [Arguments("$(Configuration)/Missing.txt")]
    [Arguments("bin/../Missing.txt")]
    [Arguments("binaries/Missing.txt")]
    public void missing_file_that_is_no_build_output(string include) => new BuildActionIncludeShouldExist()
        .ForInlineCsproj($"""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <Configuration>Release</Configuration>
             </PropertyGroup>
             <ItemGroup>
               <None Include="{include}" />
             </ItemGroup>
           </Project>
           """)
        .HasIssue(Issue.WRN("Proj0022", $"The Include '{include}' of <None> does not exist"));

    [Test]
    [Arguments("dist/", "distribution/Missing.txt")]
    [Arguments("./", "Missing.txt")]
    [Arguments("../", "Missing.txt")]
    public void missing_file_outside_output_path(string outputPath, string include) => new BuildActionIncludeShouldExist()
        .ForInlineCsproj($"""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <OutputPath>{outputPath}</OutputPath>
             </PropertyGroup>
             <ItemGroup>
               <None Include="{include}" />
             </ItemGroup>
           </Project>
           """)
        .HasIssue(Issue.WRN("Proj0022", $"The Include '{include}' of <None> does not exist"));

    [Test]
    public void missing_files_of_property_with_multiple_files() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <DataFiles>First.txt;Missing.txt;*.missing</DataFiles>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(DataFiles)" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("First.txt", "first")
        .HasIssues(
            Issue.WRN("Proj0022", "The Include 'Missing.txt' of <None> does not exist"),
            Issue.WRN("Proj0022", "The Include '*.missing' of <None> does not match any files"));
}

public class Guards
{
    [Test]
    [Arguments("CompliantCSharp.cs")]
    public void Projects_with_analyzers(string project) => new BuildActionIncludeShouldExist()
        .ForProject(project)
        .HasNoIssues();

    [Test]
    public void resolvable_expression() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(MSBuildThisFileDirectory)Existing.txt" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("Existing.txt", "existing")
        .HasNoIssues();

    [Test]
    [Arguments("docs/")]
    [Arguments("""docs\""")]
    [Arguments("$(MSBuildThisFileDirectory)docs/")]
    public void directory_with_trailing_slash(string directory) => new BuildActionIncludeShouldExist()
        .ForInlineCsproj($"""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
             </PropertyGroup>
             <ItemGroup>
               <None Include="{directory}" Pack="true" PackagePath="docs/" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("docs/Existing.txt", "existing")
        .HasNoIssues();

    [Test]
    [Arguments("../Other/bin/$(Configuration)/netstandard2.0/Other.dll")]
    [Arguments("""..\Other\bin\$(Configuration)\netstandard2.0\Other.dll""")]
    [Arguments("$(MSBuildThisFileDirectory)bin/$(Configuration)/*.dll")]
    [Arguments("obj/$(TargetFramework)/Generated.txt")]
    [Arguments("bin/Release/Other.dll")]
    public void build_output(string include) => new BuildActionIncludeShouldExist()
        .ForInlineCsproj($"""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <Configuration>Release</Configuration>
             </PropertyGroup>
             <ItemGroup>
               <None Include="{include}" Pack="true" PackagePath="analyzers/dotnet/cs" />
             </ItemGroup>
           </Project>
           """)
        .HasNoIssues();

    [Test]
    [Arguments("dist/", "$(OutputPath)Other.dll")]
    [Arguments("dist/", "dist/net11.0/Other.dll")]
    [Arguments("""..\dist\""", "../dist/Other.dll")]
    [Arguments("$(MSBuildThisFileDirectory)dist", "$(OutputPath)/Other.dll")]
    [Arguments("dist/", "../Other/bin/Release/Other.dll")]
    public void output_path(string outputPath, string include) => new BuildActionIncludeShouldExist()
        .ForInlineCsproj($"""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <OutputPath>{outputPath}</OutputPath>
             </PropertyGroup>
             <ItemGroup>
               <None Include="{include}" Pack="true" PackagePath="analyzers/dotnet/cs" />
             </ItemGroup>
           </Project>
           """)
        .HasNoIssues();

    [Test]
    public void unresolvable_expression() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(UnknownProperty)Missing.txt" />
             </ItemGroup>
           </Project>
           """)
        .HasNoIssues();

    [Test]
    public void conditional_property() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <DataDir>other/</DataDir>
               <DataDir Condition="'$(TargetFramework)' == 'net11.0'">data/</DataDir>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(DataDir)Existing.txt" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("data/Existing.txt", "existing")
        .HasNoIssues();

    [Test]
    public void property_with_multiple_files() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <DataFiles>First.txt;Second.txt</DataFiles>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(DataFiles)" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("First.txt", "first")
        .WithFile("Second.txt", "second")
        .HasNoIssues();

    [Test]
    public void property_with_empty_paths() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <DataFiles>
                 First.txt;
                 Second.txt;
               </DataFiles>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(DataFiles)" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("First.txt", "first")
        .WithFile("Second.txt", "second")
        .HasNoIssues();

    [Test]
    public void property_that_extends_itself() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <DataFiles>First.txt</DataFiles>
               <DataFiles>$(DataFiles);Second.txt</DataFiles>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(DataFiles)" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("First.txt", "first")
        .WithFile("Second.txt", "second")
        .HasNoIssues();

    [Test]
    public void property_from_conditional_import() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <DataDir>data/</DataDir>
             </PropertyGroup>
             <Import Project="Override.props" Condition="'$(UseOther)' == 'true'" />
             <ItemGroup>
               <None Include="$(DataDir)Existing.txt" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("Override.props", """
           <Project>
             <PropertyGroup>
               <DataDir>other/</DataDir>
             </PropertyGroup>
           </Project>
           """)
        .WithFile("data/Existing.txt", "existing")
        .HasNoIssues();

    [Test]
    public void property_with_import_that_can_not_be_loaded() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <DataDir>data/</DataDir>
             </PropertyGroup>
             <Import Project="$(MSBuildThisFileDirectory)Override.props" />
             <ItemGroup>
               <None Include="$(DataDir)Existing.txt" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("Override.props", """
           <Project>
             <PropertyGroup>
               <DataDir>other/</DataDir>
             </PropertyGroup>
           </Project>
           """)
        .WithFile("other/Existing.txt", "existing")
        .HasNoIssues();

    [Test]
    public void property_based_on_property_that_changes_later() => new BuildActionIncludeShouldExist()
        .ForInlineCsproj("""
           <Project Sdk="Microsoft.NET.Sdk">
             <PropertyGroup>
               <TargetFramework>net11.0</TargetFramework>
               <Root>data/</Root>
               <DataFile>$(Root)Existing.txt</DataFile>
               <Root>other/</Root>
             </PropertyGroup>
             <ItemGroup>
               <None Include="$(DataFile)" />
             </ItemGroup>
           </Project>
           """)
        .WithFile("data/Existing.txt", "existing")
        .HasNoIssues();

    [Test]
    public void includes_from_imported_props() => new BuildActionIncludeShouldExist()
        .ForTestProject(new FileInfo("../../../../../projects/BuildActionIncludeFromProps/Sub/BuildActionIncludeFromProps.csproj"))
        .HasNoIssues();

    /// <summary>This test proves that MSBuild finds `Shared.txt` at the same location.</summary>
    [Test]
    public void includes_from_imported_props_has_Shared_txt_at_same_level()
    {
        using var ctx = BuildalyzerContext.ForProject("BuildActionIncludeFromProps/Sub/BuildActionIncludeFromProps.csproj");
        
        ctx.Analyzer.Build().Results.Single().Should().HaveContent(
            new ProjectItem
            {
                ItemSpec = "Shared.txt",
            },
            new ProjectItem
            {
                ItemSpec = "../Shared.md",
                Metadata = new ProjectItem.Meta
                {
                    Link = "Shared.md",
                },
            });
    }
}
