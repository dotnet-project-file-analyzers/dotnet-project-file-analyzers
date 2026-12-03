namespace Rules.MS_Build.Define_package_validation_baseline_version;

public class Reports
{
    [Test]
    public void on_missing_node()
       => new DefinePackageValidationBaselineVersion()
       .ForProject("NoBaselineVersion.cs")
       .HasIssue(
           Issue.WRN("Proj0241", "Define the <PackageValidationBaselineVersion> node with a previously released stable version"));
}

public class Guards
{
    [Test]
    [Arguments("EmptyProject.cs")]
    [Arguments("PackageValidationDisabled.cs")]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project)
         => new DefinePackageValidationBaselineVersion()
        .ForProject(project)
        .HasNoIssues();
}
