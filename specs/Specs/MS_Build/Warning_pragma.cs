using DotNetProjectFile.CodeAnalysis;

namespace MS_Build.Warning_pragma;

public class Parses
{
    private static readonly Location None = Location.None;

    [Test]
    [Arguments("#pragma warning disable Proj0007")]
    [Arguments("#pragma warning disable Proj0007 ")]
    [Arguments("#pragma warning disable Proj0007\n")]
    [Arguments("#pragma warning disable Proj0007\t")]
    [Arguments("#pragma warning disable Proj0007\r\n")]
    [Arguments("#pragma warning disable Proj0007 with some ignored text afterwards")]
    [Arguments("  #pragma   warning   disable   Proj0007")]
    [Arguments("\r\n    #pragma   warning   disable   Proj0007")]
    public void Disable(string str)
        => WarningPragma.TryParse(str, None).Should().Be(new WarningPragma("Proj0007", true, None));

    [Test]
    [Arguments("#pragma warning restore Proj0007")]
    public void Restore(string str)
        => WarningPragma.TryParse(str, None).Should().Be(new WarningPragma("Proj0007", false, None));
}
