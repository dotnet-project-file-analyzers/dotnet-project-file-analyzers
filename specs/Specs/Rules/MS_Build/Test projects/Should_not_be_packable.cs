namespace Rules.MS_Build.Test_projects.Should_not_be_packable;

public class Reports
{
    [Test]
    public void packable_test_project()
        => new TestProjectShouldNotBePackable()
        .ForProject("PackablePublishableTestProject.cs")
        .HasIssue(Issue.WRN("Proj0450", "Set <IsPackable> to false")
        .WithSpan(05, 04, 05, 33));

    [Test]
    public void implicit_packable_test_project()
        => new TestProjectShouldNotBePackable()
        .ForProject("ImplicitPackablePublishableTestProject.cs")
        .HasIssue(Issue.WRN("Proj0450", "Set <IsPackable> to false")
        .WithSpan(00, 00, 00, 32));

    [Test]
    public void pack_as_tool_test_project() => new TestProjectShouldNotBePackable()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <IsTestProject>true</IsTestProject>
            <IsPackable>false</IsPackable>
            <PackAsTool>true</PackAsTool>
          </PropertyGroup>

        </Project>
        """)
        .HasIssue(Issue.WRN("Proj0450", "Set <IsPackable> to false")
        .WithSpan(05, 04, 05, 34));
}

public class Guards
{
    [Test]
    public void not_packable() => new TestProjectShouldNotBePackable()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <IsTestProject>true</IsTestProject>
            <IsPackable>false</IsPackable>
          </PropertyGroup>

        </Project>
        """)
        .HasNoIssues();

    [Test]
    public void non_packable_test_project()
        => new TestProjectShouldNotBePackable()
        .ForProject("TestProject.cs")
        .HasNoIssues();

    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void non_test_project(string project)
         => new TestProjectShouldNotBePackable()
        .ForProject(project)
        .HasNoIssues();
}
