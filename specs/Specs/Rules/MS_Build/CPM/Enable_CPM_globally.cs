namespace Rules.MS_Build.Enable_CPM_globally;

public class Reports
{
    [Test]
    public void enabling_locally()
        => new EnableCentralPackageManagementCentrally()
        .ForProject("EnableCPMLocally.cs")
        .HasIssue(Issue.WRN("Proj0802", "Enable <ManagePackageVersionsCentrally> in 'Directory.Packages.props' or a shared props file")
        .WithSpan(04, 04, 04, 73));
}

public class Guards
{
    [Test]
    public void Projects_with_CPM_file()
        => new EnableCentralPackageManagementCentrally()
       .ForProject("UseCPM.cs")
       .HasNoIssues();

    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    [Arguments("NoCPM.cs")]
    public void Projects_explicitly_without_CPM(string project)
         => new EnableCentralPackageManagementCentrally()
        .ForProject(project)
        .HasNoIssues();
}
