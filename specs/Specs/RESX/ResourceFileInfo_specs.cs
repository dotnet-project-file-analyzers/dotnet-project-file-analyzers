using DotNetProjectFile.IO;
using DotNetProjectFile.Resx;
using System.Globalization;

namespace RESX.ResourceFileInfo_specs;

public class Culture
{
    [Test]
    [Arguments("no-dots.resx", "")]
    [Arguments("dutch.nl-NL.resx", "nl-NL")]
    [Arguments("english.en.resx", "en")]
    [Arguments("this.is.not-a-culture.resx", "")]
    [Arguments("Can/Work/With/paths.es.resx", "es")]
    public void Resolved_from_file(string file, string culture)
    {
        var expected = culture == ""
            ? CultureInfo.InvariantCulture
            : CultureInfo.GetCultureInfo(culture);
        new ResourceFileInfo(IOFile.Parse(file)).Culture.Should().Be(expected);
    }
}