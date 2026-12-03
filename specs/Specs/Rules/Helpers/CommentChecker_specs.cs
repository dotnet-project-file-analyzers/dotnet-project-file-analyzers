using DotNetProjectFile.Analyzers.Helpers;

namespace Rules.Helpers.CommentChecker_specs;

public class Detects_commented_out_XML
{
    [Test]
    [Arguments(""" PackageReference Include="System.Text.Json"" Version="9.0.0" /""")]
    [Arguments("""ItemGroup""")]
    public void with_replaced_tags(string comment)
        => CommentChecker.ContainsXml(comment).Should().NotBeNull();

    [Test]
    [Arguments("""Was <Import Project="../props/common.prop"/> """)]
    [Arguments("""<Import Project="../props/common.prop"/> """)]
    [Arguments("""<Import Project="../props/common.prop" /> """)]
    [Arguments("""Somewhere <br> in my text""")]
    public void containing_XML_tags(string comment)
        => CommentChecker.ContainsXml(comment).Should().NotBeNull();
}

public class Guards
{
    [Test]
    [Arguments(""" SingleWord """)]
    public void containing_single_word_with_spacing(string comment)
        => CommentChecker.ContainsXml(comment).Should().BeNull();
}
