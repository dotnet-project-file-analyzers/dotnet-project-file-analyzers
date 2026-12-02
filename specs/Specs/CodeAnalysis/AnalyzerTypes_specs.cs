using DotNetProjectFile.CodeAnalysis;
using DotNetProjectFile.IO;

namespace CodeAnalysis.AnalyzerTypes_specs;

public class MsBuild_matches
{
    [Test]
    [Arguments(".net.csproj")]
    [Arguments(@"C:\code\repo\.net.csproj")]
    public void SDK(string file) => AnalyzerTypes.MsBuild(DotNetProjectFile.IO.IOFile.Parse(file)).Should().Be(AnalyzerType.SDK);

    [Arguments("project.csproj")]
    [Test]
    [Arguments(@"C:\code\repo\project.csproj")]
    public void MSBuildProject(string file) => AnalyzerTypes.MsBuild(DotNetProjectFile.IO.IOFile.Parse(file)).Should().Be(AnalyzerType.MSBuildProject);

    [Arguments("Directory.Build.props")]
    [Arguments(@"C:\code\repo\Directory.Build.props")]
    [Test]
    [Arguments(@"C:\code\repo\directory.build.props")]
    public void DirectoryBuildProps(string file) => AnalyzerTypes.MsBuild(DotNetProjectFile.IO.IOFile.Parse(file)).Should().Be(AnalyzerType.DirectoryBuildProps);

    [Arguments("Directory.Build.targets")]
    [Arguments(@"C:\code\repo\Directory.Build.targets")]
    [Test]
    [Arguments(@"C:\code\repo\directory.build.targets")]
    public void DirectoryBuildTargets(string file) => AnalyzerTypes.MsBuild(DotNetProjectFile.IO.IOFile.Parse(file)).Should().Be(AnalyzerType.DirectoryBuildTargets);

    [Arguments("Directory.Packages.props")]
    [Arguments(@"C:\code\repo\Directory.Packages.props")]
    [Test]
    [Arguments(@"C:\code\repo\directory.packages.props")]
    public void DirectoryPackagesProps(string file) => AnalyzerTypes.MsBuild(DotNetProjectFile.IO.IOFile.Parse(file)).Should().Be(AnalyzerType.DirectoryPackagesProps);

    [Arguments("shared.props")]
    [Arguments("shared.targets")]
    [Test]
    [Arguments(@"C:\code\repo\shared.props")]
    [Arguments(@"C:\code\repo\shared.targets")]
    public void MSBuildProps(string file) => AnalyzerTypes.MsBuild(DotNetProjectFile.IO.IOFile.Parse(file)).Should().Be(AnalyzerType.MSBuildProps);

    [Arguments("file.exe")]
    [Test]
    [Arguments("file.dll")]
    [Arguments(@"C:\code\repo\file.cs")]
    [Arguments(@"C:\code\repo\file.vb")]
    public void known_files_only(string file) => AnalyzerTypes.MsBuild(DotNetProjectFile.IO.IOFile.Parse(file)).Should().BeNull();
}
