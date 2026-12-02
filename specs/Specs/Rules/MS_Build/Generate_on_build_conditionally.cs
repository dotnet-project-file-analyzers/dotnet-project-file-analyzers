namespace Rules.MS_Build.Generate_on_build_conditionally;

public class Reports
{
    [Test]
    public void on_unconditional_package_generation()
       => new GeneratePackageOnBuildConditionally()
       .ForProject("GeneratePackageOnBuildUnconditionally.cs")
       .HasIssue(
           Issue.WRN("Proj0242", "Add a condition to <GeneratePackageOnBuild>").WithSpan(4, 4, 4, 57));
}

public class Guards
{
    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    [Arguments("EmptyProject.cs")]
    public void Projects_without_issues(string project)
         => new GeneratePackageOnBuildConditionally()
        .ForProject(project)
        .HasNoIssues();
}
