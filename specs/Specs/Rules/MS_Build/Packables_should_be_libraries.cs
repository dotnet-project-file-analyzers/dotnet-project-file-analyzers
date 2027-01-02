namespace Rules.MS_Build.Packables_should_be_libraries;

public class Reports
{
    [Test]
    public void on_EXE_output() => new PackablesShouldBeLibraries()
       .ForInlineCsproj("""
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>exe</OutputType>
    <IsPackable>true</IsPackable>
  </PropertyGroup>

</Project>
""")
        .HasIssues(
            Issue.ERR("CS5001", "Program does not contain a static 'Main' method suitable for an entry point"),
            Issue.WRN("Proj0219", "The <IsPackable> node is set to 'true' but the <OutputType> is not 'Library'").WithSpan(0, 0, 0, 32));

    [Test]
    public void on_EXE_output_with_IsPackable_from_build_property() => new PackablesShouldBeLibraries()
       .ForInlineCsproj("""
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>exe</OutputType>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

</Project>
""")
       .WithBuildProperty("IsPackable", "true")
        .HasIssues(
            Issue.ERR("CS5001", "Program does not contain a static 'Main' method suitable for an entry point"),
            Issue.WRN("Proj0219", "The <IsPackable> node is set to 'true' but the <OutputType> is not 'Library'").WithSpan(0, 0, 0, 32));
}

public class Guards
{
    [Test]
    public void on_EXE_output_packed_as_tool() => new PackablesShouldBeLibraries()
       .ForInlineCsproj("""
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>exe</OutputType>
    <IsPackable>true</IsPackable>
    <PackAsTool>true</PackAsTool>
  </PropertyGroup>

</Project>
""")
        .HasIssues(
            Issue.ERR("CS5001", "Program does not contain a static 'Main' method suitable for an entry point"));

    [Test]
    public void on_EXE_output_with_IsPackable_false_from_build_property() => new PackablesShouldBeLibraries()
       .ForInlineCsproj("""
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>exe</OutputType>
  </PropertyGroup>

</Project>
""")
       .WithBuildProperty("IsPackable", "false")
        .HasIssues(
            Issue.ERR("CS5001", "Program does not contain a static 'Main' method suitable for an entry point"));

    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project) => new PackablesShouldBeLibraries()
        .ForProject(project)
        .HasNoIssues();
}
