using DotNetProjectFile.IO;
using System.IO;

namespace IO_specs;

public class IO_Directory
{
    [Test]
    public void Files_supports_absolute_paths()
    {
        var file = typeof(IO_Directory).Assembly.Location;

        var found = IODirectory.Parse(Path.GetTempPath()).Files(file)!.ToArray();

        found.Should().ContainSingle().Which.Should().Be(IOFile.Parse(file));
    }

    [Test]
    public void Files_supports_absolute_paths_with_shared_directory()
    {
        var file = new FileInfo(typeof(IO_Directory).Assembly.Location);

        var found = IODirectory.Parse(file.Directory!.Parent!.FullName).Files($"{file.DirectoryName}/../{file.Directory.Name}/{file.Name}")!.ToArray();

        found.Should().ContainSingle().Which.Should().Be(IOFile.Parse(file.FullName));
    }

    [Test]
    public void Files_supports_relative_paths()
    {
        var file = new FileInfo(typeof(IO_Directory).Assembly.Location);

        var found = IODirectory.Parse(file.Directory!.Parent!.FullName).Files($"{file.Directory.Name}/{file.Name}")!.ToArray();

        found.Should().ContainSingle().Which.Should().Be(IOFile.Parse(file.FullName));
    }

    [Test]
    [Arguments("code/project/src", "code/project/src", "code/project/src")]
    [Arguments("code/project/src", "code/project/specs/IO", "code/project")]
    [Arguments("code/project", "code/project/src", "code/project")]
    [Arguments("code/project", "code/projects", "code")]
    [Arguments("code/project", "other/project", "")]
#if Is_Windows
    [Arguments("""C:\GIT\project\src""", "C:/git/project/specs", """C:\GIT\project""")]
#endif
    public void SharedWith(string directory, string other, string shared)
        => IODirectory.Parse(directory).SharedWith(IODirectory.Parse(other)).ToString("/")
        .Should().Be(IODirectory.Parse(shared).ToString("/"));
}
