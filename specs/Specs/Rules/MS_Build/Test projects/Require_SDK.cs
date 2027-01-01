namespace Rules.MS_Build.Test_projects.Require_SDK;

public class Reports
{
    [Test]
    public void publishable_test_project()
        => new TestProjectsRequireSdk()
        .ForProject("TestProjectWithoutSdk.cs")
        .HasIssue(Issue.WRN("Proj0452", @"Include <PackageReference Include=""Microsoft.NET.Test.Sdk"" PrivateAssets =""all"" />")
        .WithSpan(00, 00, 00, 32));

    [Test]
    [Arguments("9.0.311")]
    [Arguments("10.0.100")]
    public void test_project_without_testing_platform(string sdkVersion)
        => new TestProjectsRequireSdk()
        .ForProject("TestProjectWithoutSdk.cs")
        .WithBuildProperty("NETCoreSdkVersion", sdkVersion)
        .WithBuildProperty("IsTestingPlatformApplication", "false")
        .WithBuildProperty("TestingPlatformDotnetTestSupport", "true")
        .HasIssue(Issue.WRN("Proj0452", @"Include <PackageReference Include=""Microsoft.NET.Test.Sdk"" PrivateAssets =""all"" />"));

    [Test]
    [Arguments("8.0.428", "")]
    [Arguments("9.0.311", "false")]
    public void testing_platform_not_used_by_dotnet_test(string sdkVersion, string dotnetTestSupport)
        => new TestProjectsRequireSdk()
        .ForProject("TestProjectWithoutSdk.cs")
        .WithBuildProperty("NETCoreSdkVersion", sdkVersion)
        .WithBuildProperty("IsTestingPlatformApplication", "true")
        .WithBuildProperty("TestingPlatformDotnetTestSupport", dotnetTestSupport)
        .HasIssue(Issue.WRN("Proj0452", @"Include <PackageReference Include=""Microsoft.NET.Test.Sdk"" PrivateAssets =""all"" />"));

    [Test]
    public void SDK_without_test_project()
        => new TestProjectsRequireSdk()
        .ForProject("TestSdkOnly.cs")
        .HasIssue(Issue.WRN("Proj0453", "Set <IsTestProject> to true")
        .WithSpan(00, 00, 00, 32));
}

public class Guards
{
    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    [Arguments("TestProject.cs")]
    public void non_test_project(string project)
         => new TestProjectsRequireSdk()
        .ForProject(project)
        .HasNoIssues();

    [Test]
    public void TUnit_test_project()
        => new TestProjectsRequireSdk()
        .ForProject("TUnitTestProject.cs")
        .WithBuildProperty("IsTestingPlatformApplication", "true")
        .WithBuildProperty("TestingPlatformDotnetTestSupport", "true")
        .HasNoIssues();

    [Test]
    [Arguments("8.0.428", "true")]
    [Arguments("9.0.311", "true")]
    [Arguments("10.0.100", "")]
    [Arguments("11.0.101", "false")]
    public void testing_platform(string sdkVersion, string dotnetTestSupport)
        => new TestProjectsRequireSdk()
        .ForProject("TestProjectWithoutSdk.cs")
        .WithBuildProperty("NETCoreSdkVersion", sdkVersion)
        .WithBuildProperty("IsTestingPlatformApplication", "true")
        .WithBuildProperty("TestingPlatformDotnetTestSupport", dotnetTestSupport)
        .HasNoIssues();
}
