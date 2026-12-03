using DotNetProjectFile.IO;

namespace IO_specs;

public class Globs
{
    public class Match
    {
        [Test]
        [Arguments("?", "X")]
        [Arguments("*", "Hello")]
        [Arguments("**", "docs/test.md")]
        [Arguments("Hello", "Hello")]
        [Arguments("[He]", "H")]
        [Arguments("[He]", "e")]
        [Arguments("[!He]", "E")]
        [Arguments("[!He]", "x")]
        [Arguments("{cs,vbproj,csproj}", "cs")]
        [Arguments("{cs,vbproj,csproj}", "vbproj")]
        [Arguments("{cs,vbproj,csproj}", "csproj")]
        [Arguments("he?o", "helo")]
        [Arguments("he?o", "hero")]
        [Arguments("he*o", "hello")]
        [Arguments("he*o*ld", "helloWorld")]
        [Arguments("file.{cs,vbproj,csproj}.next", "file.csproj.next")]
        [Arguments("""Generated\ Files/""", "Generated Files/")]
        public void globs(string glob, string value)
            => Glob.TryParse(glob)!.Value.IsMatch(value).Should().BeTrue();
    }

    public class Do_not_match
    {
        [Test]
        [Arguments("?", "12")]
        [Arguments("*", "docs/test.md")]
        [Arguments("Hello", "hello")]
        [Arguments("Hello", "Hello girl")]
        [Arguments("[He]", "h")]
        [Arguments("[He]", "E")]
        [Arguments("[He]", "z")]
        [Arguments("[!He]", "H")]
        [Arguments("[!He]", "e")]
        [Arguments("{cs,vbproj,csproj}", "md")]
        [Arguments("he*o*ld", "hellxWxrld")]
        [Arguments("he?o", "sho")]
        [Arguments("he?o", "to long")]
        public void globs(string glob, string value)
            => Glob.TryParse(glob)!.Value.IsMatch(value).Should().BeFalse();
    }

    public class Parses
    {
        [Test]
        [Arguments("?")]
        [Arguments("*")]
        [Arguments("**")]
        [Arguments("*.*")]
        [Arguments("[Hh]ello.*")]
        [Arguments("[!H]ello.*")]
        [Arguments("*.{cs,vb,csproj}")]
        [Arguments("*.{cs,{vb,vpproj},csproj}")]
        [Arguments("*.{cs,{vb,vpproj}csproj}")]
        [Arguments("""Generated\ Files/""", "Generated Files/")]
        public void globs(string str, string? match = null)
            => Glob.TryParse(str).Should().NotBeNull().And.Subject.ToString().Should().Be(match ?? str);
    }

    public class Can_not_parse
    {
        [Test]
        [Arguments(",")]
        [Arguments("[")]
        [Arguments("{}")]
        [Arguments("{}}")]
        [Arguments("[[TestAttribute]]")]
        
        [Arguments("[]")]
        [Arguments("{cs,vb}}")]
        public void globs(string str)
            => Glob.TryParse(str).Should().BeNull();
    }
}
