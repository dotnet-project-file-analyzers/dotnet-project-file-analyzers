namespace Rules.MS_Build.Project_file_could_not_be_located;

public class Has_no_issues
{
    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    [Arguments("NoAdditionalFiles.cs")]
    public void For(string project)
        => new GuardUnsupported()
        .ForProject(project)
        .HasNoIssues();
}
