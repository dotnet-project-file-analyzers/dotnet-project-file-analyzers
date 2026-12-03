using DotNetProjectFile.Licensing;

namespace Licensing.Url_specs;

public class From_url
{
    [Test]
    [Arguments(null, null)]
    [Arguments("", null)]
    [Arguments("www.github.com/", null)]
    [Arguments("https://opensource.org/licenses/Apache-2.0", "Apache-2.0")]
    [Arguments("https://opensource.org/licenses/Apache-2.0/", "Apache-2.0")]
    [Arguments("http://opensource.org/licenses/Apache-2.0", "Apache-2.0")]
    [Arguments("http://opensource.org/licenses/Apache-2.0/", "Apache-2.0")]
    [Arguments("opensource.org/licenses/Apache-2.0", "Apache-2.0")]
    [Arguments("opensource.org/licenses/Apache-2.0/", "Apache-2.0")]
    [Arguments("https://www.opensource.org/licenses/Apache-2.0", "Apache-2.0")]
    [Arguments("https://www.opensource.org/licenses/Apache-2.0/", "Apache-2.0")]
    [Arguments("http://www.opensource.org/licenses/Apache-2.0", "Apache-2.0")]
    [Arguments("http://www.opensource.org/licenses/Apache-2.0/", "Apache-2.0")]
    [Arguments("www.opensource.org/licenses/Apache-2.0", "Apache-2.0")]
    [Arguments("www.opensource.org/licenses/Apache-2.0/", "Apache-2.0")]
    [Arguments("https://licenses.nuget.org/MIT", "MIT")]
    [Arguments("https://licenses.nuget.org/MIT/", "MIT")]
    [Arguments("http://licenses.nuget.org/MIT", "MIT")]
    [Arguments("http://licenses.nuget.org/MIT/", "MIT")]
    [Arguments("licenses.nuget.org/MIT", "MIT")]
    [Arguments("licenses.nuget.org/MIT/", "MIT")]
    [Arguments("https://www.licenses.nuget.org/MIT", "MIT")]
    [Arguments("https://www.licenses.nuget.org/MIT/", "MIT")]
    [Arguments("http://www.licenses.nuget.org/MIT", "MIT")]
    [Arguments("http://www.licenses.nuget.org/MIT/", "MIT")]
    [Arguments("www.licenses.nuget.org/MIT", "MIT")]
    [Arguments("www.licenses.nuget.org/MIT/", "MIT")]
    [Arguments("https://spdx.org/licenses/BSD-3-Clause.html", "BSD-3-Clause")]
    [Arguments("http://spdx.org/licenses/BSD-3-Clause.html/", "BSD-3-Clause")]
    [Arguments("www.spdx.org/licenses/BSD-3-Clause.html", "BSD-3-Clause")]
    [Arguments("https://ianhammondcooper.mit-license.org/", "MIT")]
    [Arguments("https://microsoft.mit-license.org/", "MIT")]
    [Arguments("https://dotnet-project-file-analyzers.mit-license.org/", "MIT")]
    [Arguments("https://www.apache.org/licenses/LICENSE-2.0", "Apache-2.0")]
    [Arguments("https://www.gnu.org/licenses/lgpl.html", "LGPL-3.0-only")]
    [Arguments("https://www.gnu.org/licenses/agpl.html", "AGPL-3.0-only")]
    [Arguments("https://www.gnu.org/licenses/gpl.html", "GPL-3.0-only")]
    [Arguments("https://www.opensource.org/licenses/bsd-license.php", "BSD-2-Clause")]
    [Arguments("https://www.opensource.org/licenses/mit-license.php", "MIT")]
    [Arguments("https://www.eclipse.org/org/documents/edl-v10.php", "BSD-3-Clause")]
    [Arguments("https://svnweb.freebsd.org/base/head/include/ifaddrs.h?revision=326823", "BSD-1-Clause")]
    [Arguments("http://go.microsoft.com/fwlink/?LinkId=329770", "MIT")]
    [Arguments("https://github.com/dotnet/corefx/blob/master/LICENSE.TXT", "MIT")]
    [Arguments("https://github.com/dotnet/coreclr/blob/master/LICENSE.TXT", "MIT")]
    [Arguments("https://raw.githubusercontent.com/aspnet/AspNetCore/2.0.0/LICENSE.txt", "Apache-2.0")]
    [Arguments("https://raw.githubusercontent.com/aspnet/Home/2.0.0/LICENSE.txt", "Apache-2.0")]
    [Arguments("https://github.com/dotnet/standard/blob/master/LICENSE.TXT", "MIT")]
    public void Results_in(string? url, string? expected)
    {
        expected ??= Licenses.Unknown.Expression;

        Licenses.FromUrl(url).Expression.Should().Be(expected);
    }
}
