using DotNetProjectFile.Analyzers.Helpers;

namespace Rules.ToDoChecker_specs;

public class Is_issue
{
    [Test]
    public void starts_with() => ToDoChecker.IsIssue("TODO: update implementation").Should().Be("TODO");

    [Test]
    [Arguments("TODO")]
    [Arguments("todo")]
    [Arguments("TODOs")]
    [Arguments("TO-DOs")]
    [Arguments("TODO's")]
    [Arguments("TO DO")]
    [Arguments("TO-DO")]
    [Arguments("FIX-me")]
    [Arguments("FIX me")]
    [Arguments("FIXME")]
    public void equals(string txt) => ToDoChecker.IsIssue(txt).Should().Be(txt);

    [Test]
    public void contains() => ToDoChecker.IsIssue(@"
        // TODO: adjust code
        ")
        .Should().Be("TODO");
}

public class No_issue
{
    [Test]
    [Arguments("mastodonts")]
    [Arguments("todolella")]
    public void part_of_word(string txt) => ToDoChecker.IsIssue(txt).Should().BeNull();
}
