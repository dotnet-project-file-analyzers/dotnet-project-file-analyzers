namespace Rules.SDK.Avoid_compile_items;

public class Reports
{
    [Test]
    public void SDK_with_compile_items() => new AvoidCompileItemInSdk()
        .ForSdkProject("SdkWithCompileItems")
        .HasIssue(Issue
            .WRN("Proj0700", "The .net.csproj SDK project should not contain <Compile> items")
            .WithSpan(5, 04, 5, 33)
            .WithPath(".net.csproj"));
}

public class Guards
{
    [Test]
    [Arguments("DotnetProjectFilesSdk.sdk")]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project) => new AvoidCompileItemInSdk()
        .ForProject(project)
        .HasNoIssues();
}
