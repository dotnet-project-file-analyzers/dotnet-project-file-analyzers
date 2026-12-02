using DotNetProjectFile.MsBuild;

namespace MsBuild.MsBuildExprssion_specs;

public class Parsing
{
    [Test]
    [Arguments("   $(Trim)  ", "$(Trim)")]
    [Arguments("$(With a $ insight)")]
    [Arguments("$(B)")]
    [Arguments("$(MyVariable)")]
    [Arguments("""$([System.DateTime]::UtcNow.ToString("yyyy-MM-dd"))""")]
    public void Text(string str, string? expected = null)
        => MsBuildExpression.TryParse(str).ToString().Should().Be(expected ?? str);

    [Test]
    [Arguments("$(One) Two $(Three) $(Four", "$(One)", "$(Three)")]
    public void All(string str, params string[] parsed)
        => MsBuildExpression.ParseAll(str).Select(v => v.ToString())
        .Should().BeEquivalentTo(parsed);

    [Test]
    [Arguments("$")]
    [Arguments("$$(Double)")]
    [Arguments("$()")]
    [Arguments("$ABC(D)")]
    [Arguments("$))(A)")]
    [Arguments("$(NoClosing")]
    [Arguments("(NoClosingDolar)")]
    public void Fails(string str)
        => MsBuildExpression.ParseAll(str).Should().BeEmpty();
}
