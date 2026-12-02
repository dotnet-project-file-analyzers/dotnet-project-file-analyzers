using DotNetProjectFile.IO;

namespace IO_specs;

public class IO_Path
{
    [Test]
    [Arguments("TEMP/my_file.cs", "my_file.cs", null)]
    [Arguments("TEMP/my_file.cs", "./my_file.cs", null)]
    [Arguments(
        "code/qowaiv-analyzers/src/Qowaiv.CodeAnalysis.CSharp/Qowaiv.CodeAnalysis.CSharp.csproj",
        /*...........*/ "../../src/Qowaiv.CodeAnalysis.CSharp/Qowaiv.CodeAnalysis.CSharp.csproj",
        null)]
    [Arguments("TEMP/MY_FILE.cs", "./my_file.cs", "MY_FILE.cs")]
    [Arguments("TEMP/test/path/my_file.cs", "./test/../TEST/Path/My_file.cs", "test/path/my_file.cs")]
    public void CaseCompare(string file, string selector, string? compare)
        => IOPath.CaseCompare(IOFile.Parse(file), IOFile.Parse(selector)).Should().Be(compare);

    [Test]
    [Arguments("""/unix path""")]
#if Is_Windows
    [Arguments("""C:\path\with\backward slashes""")]
    [Arguments("""C:/path/with/forward slashes""")]
    [Arguments("""\\server path""")]
#endif
    public void IsFullyQualified(string path)
        => IOPath.IsFullyQualified(path).Should().BeTrue();

    [Test]
    [Arguments("current")]
    [Arguments("./current")]
    [Arguments("../parent")]
    public void Is_not_FullyQualified(string path)
        => IOPath.IsFullyQualified(path).Should().BeFalse();

#if Is_Windows
    [Test]
    public void has_backslash_separator()
        => IOPath.Separator.Should().Be('\\');

    [Test]
    public void Is_case_insensitive_on_windows()
        => IOPath.IsCaseSensitive.Should().BeFalse();
#else
    [TestAttribute]
    public void has_forwardslash_separator()
        => IOPath.Separator.Should().Be('/');

    [TestAttribute]
    public void Is_case_sensitive()
        => IOPath.IsCaseSensitive.Should().BeTrue();
#endif
}
