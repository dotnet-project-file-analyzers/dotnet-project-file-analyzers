namespace Rules.MS_Build.Enable_package_validation;

public class Reports
{
    [Test]
    public void on_missing_node()
       => new EnablePackageValidation()
       .ForProject("EmptyProject.cs")
       .HasIssue(
           Issue.WRN("Proj0240", "Define the <EnablePackageValidation> node with value 'true' or define the <IsPackable> node with value 'false' or define the <DevelopmentDependency> node with value 'true'"));

    [Test]
    public void on_disabled()
       => new EnablePackageValidation()
       .ForProject("PackageValidationDisabled.cs")
       .HasIssue(
           Issue.WRN("Proj0240", "Define the <EnablePackageValidation> node with value 'true' or define the <IsPackable> node with value 'false' or define the <DevelopmentDependency> node with value 'true'"));

    [Test]
    public void on_pack_as_tool() => new EnablePackageValidation()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <IsPackable>false</IsPackable>
            <PackAsTool>true</PackAsTool>
          </PropertyGroup>

        </Project>
        """)
        .HasIssue(
            Issue.WRN("Proj0240", "Define the <EnablePackageValidation> node with value 'true' or define the <IsPackable> node with value 'false' or define the <DevelopmentDependency> node with value 'true'"));
}

public class Guards
{
    [Test]
    public void not_packable() => new EnablePackageValidation()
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
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project)
         => new EnablePackageValidation()
        .ForProject(project)
        .HasNoIssues();
}
