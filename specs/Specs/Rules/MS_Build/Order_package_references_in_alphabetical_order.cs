namespace Rules.MS_Build.Order_package_references_in_alphabetical_order;

public class Reports
{
    [Test]
    public void on_not_alphabetical_order()
       => new OrderPackageReferencesAlphabetically()
       .ForProject("NonAlphabeticalPackageReferences.cs")
       .HasIssue(
           Issue.WRN("Proj0015", "Package 'Qowaiv.Analyzers.CSharp' is not ordered alphabetically and should appear before 'StyleCop.Analyzers'").WithSpan(9, 04, 9, 74));
}

public class Guards
{
    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project)
         => new OrderPackageReferencesAlphabetically()
        .ForProject(project)
        .HasNoIssues();
}
