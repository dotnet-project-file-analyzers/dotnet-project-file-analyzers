using DotNetProjectFile.Git;

namespace Git.GitIgnoreFile_specs;

public class Parses
{
    [Test]
    [Arguments("gitignore-0001-lines.txt", 1)]
    [Arguments("gitignore-0005-lines.txt", 4)]
    [Arguments("gitignore-0344-lines.txt", 179)]
    [Arguments("gitignore-0606-lines.txt", 225)]
    public void Embedded(string file, int count)
    {
        var tree = Files.Tree(file);
        var ignore = GitIgnoreFile.Parse(tree);
        ignore.Entries.Should().HaveCount(count);
    }
}
