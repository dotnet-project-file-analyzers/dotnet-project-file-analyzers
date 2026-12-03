using DotNetProjectFile.IO;

namespace IO_specs;

public class IO_File
{
    [Test]
    [Arguments("/", "./root/test/somefile.txt")]
    [Arguments("\\", @".\root\test\somefile.txt")]
    public void Supports_formatting(string format, string formatted)
        => IOFile.Parse("./root/test/somefile.txt").ToString(format).Should().Be(formatted);

    [Test]
    public void Is_separator_agnostic()
        => IOFile.Parse(".\\root\\test\\somefile.txt").Should().Be(IOFile.Parse("./root/test/somefile.txt"));

    [Test]
    [Arguments(@"c:\Program Files\Microsoft.NET")]
    public void Supports_type_conversion(string path)
        => IOFile.Parse(path).Should().Be(IOFile.Parse(@"c:\Program Files\Microsoft.NET"));

    [Test]
    [Arguments("one\\test.txt", "one/test.txt")]
    [Arguments("one\\two/test.txt", "one/two/test.txt")]
    [Arguments("one/./test.txt", "one/test.txt")]
    [Arguments("../../test.txt", "../../test.txt")]
    [Arguments("./../../test.txt", "./../../test.txt")]
    [Arguments("./one/two/../../test.txt", "./test.txt")]
    [Arguments("one/../../test.txt", "../test.txt")]
    [Arguments("./one/../../test.txt", "./../test.txt")]
    public void normalizes_path(string path, string normalized)
        => IOFile.Parse(path).ToString("/").Should().Be(normalized);
}
