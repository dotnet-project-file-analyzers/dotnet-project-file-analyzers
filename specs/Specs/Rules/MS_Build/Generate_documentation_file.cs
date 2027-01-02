namespace Rules.MS_Build.Generate_documentation_file;

public class Reports
{
    [Test]
    public void on_missing_property() => new EnableGenerateDocumentationFile()
        .ForProject("GenerateDocumentationFileMissing.cs")
        .HasIssue(Issue.WRN("Proj0244", "Define the <GenerateDocumentationFile> node with value 'true' or define the <DocumentationFile> node with a valid file path or define the <IsPackable> node with value 'false'")
        .WithSpan(00, 00, 00, 32));

    [Test]
    public void on_disabled_property() => new EnableGenerateDocumentationFile()
        .ForProject("GenerateDocumentationFileDisabledWithoutFile.cs")
        .HasIssue(Issue.WRN("Proj0244", "Define the <GenerateDocumentationFile> node with value 'true' or define the <DocumentationFile> node with a valid file path or define the <IsPackable> node with value 'false'")
        .WithSpan(05, 04, 05, 64));

    [Test]
    public void on_disabled_property_with_file_path() => new EnableGenerateDocumentationFile()
        .ForProject("GenerateDocumentationFileDisabledWithFile.cs")
        .HasIssue(Issue.WRN("Proj0244", "Define the <GenerateDocumentationFile> node with value 'true' or define the <DocumentationFile> node with a valid file path or define the <IsPackable> node with value 'false'")
        .WithSpan(05, 04, 05, 64));

    [Test]
    public void on_missing_property_with_empty_file_path() => new EnableGenerateDocumentationFile()
        .ForProject("GenerateDocumentationFileMissingWithEmptyFile.cs")
        .HasIssue(Issue.WRN("Proj0244", "Define the <GenerateDocumentationFile> node with value 'true' or define the <DocumentationFile> node with a valid file path or define the <IsPackable> node with value 'false'")
        .WithSpan(05, 04, 05, 43));

    [Test]
    public void on_pack_as_tool() => new EnableGenerateDocumentationFile()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <IsPackable>false</IsPackable>
            <PackAsTool>true</PackAsTool>
          </PropertyGroup>

        </Project>
        """)
        .HasIssue(Issue.WRN("Proj0244", "Define the <GenerateDocumentationFile> node with value 'true' or define the <DocumentationFile> node with a valid file path or define the <IsPackable> node with value 'false'")
        .WithSpan(00, 00, 00, 32));
}

public class Guards
{
    [Test]
    public void not_packable() => new EnableGenerateDocumentationFile()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <IsPackable>false</IsPackable>
          </PropertyGroup>

        </Project>
        """)
        .HasNoIssues();

    [Test]
    public void developement_dependencies() => new EnableGenerateDocumentationFile()
        .ForInlineCsproj(@"
<Project Sdk=""Microsoft.NET.Sdk"">

  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <DevelopmentDependency>true</DevelopmentDependency>
    <IsPackable>true</IsPackable>
  </PropertyGroup>

</Project>").HasNoIssues();

    [Test]
    [Arguments("TestProject.cs")]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    [Arguments("GenerateDocumentationFileEnabled.cs")]
    [Arguments("GenerateDocumentationFileEnabledWithFile.cs")]
    [Arguments("GenerateDocumentationFileMissingWithFile.cs")]
    public void Projects_without_issues(string project) => new EnableGenerateDocumentationFile()
        .ForProject(project)
        .HasNoIssues();
}
