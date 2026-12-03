using Grammr.Lexers;
using static Grammr.Lexers.Shared;

namespace Lexer_specs;

public class EndOfLine
{
    [Test]
    [Arguments("\n", "\n")]
    [Arguments("\r\n", "\r\n")]
    [Arguments("\nNext line", "\n")]
    [Arguments("\r\nNext line", "\r\n")]
    public void Matches(string src, string match)
        => eol.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments(" ")]
    [Arguments("Some text ")]
    public void Does_not_match(string src)
        => eol.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => eol.ToString().Should().Be("[eol]");
}

public class EndOfStream
{
    [Test]
    [Arguments("", "")]
    public void Matches(string src, string match)
        => eos.Should().Match(match, from: src);

    [Test]
    [Arguments("\r\n")]
    [Arguments(" ")]
    [Arguments("Some text ")]
    public void Does_not_match(string src)
        => eos.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => eos.ToString().Should().Be("[eos]");
}

public class Whitespace
{
    [Test]
    [Arguments("\t", "\t")]
    [Arguments(" ", " ")]
    [Arguments("    ", "    ")]
    [Arguments(" \t   ", " \t   ")]
    public void Matches(string src, string match)
        => ws.Should().Match(match, from: src);

    [Test]
    [Arguments("\r\n")]
    [Arguments("")]
    [Arguments("Some text")]
    public void Does_not_match(string src)
        => ws.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => ws.ToString().Should().Be("match(IsWhitespace)");
}

public class Char
{
    private readonly Lexer lexer = ch('x');

    [Test]
    [Arguments("x", "x")]
    [Arguments("x as first", "x")]
    public void Match(string src, string match)
        => lexer.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("y as first")]
    public void Does_not_match(string src)
        => lexer.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("ch(x)");
}

public class String
{
    private readonly Lexer lexer = str("grammr");

    [Test]
    [Arguments("grammr", "grammr")]
    [Arguments("grammrasfirstword", "grammr")]
    [Arguments("grammr as first word", "grammr")]
    public void Parses(string src, string match)
        => lexer.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("not starting with grammr")]
    public void Does_not_match(string src)
        => lexer.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("str(grammr)");
}

public class Range
{
    private readonly Lexer lexer = range("x-z");

    [Test]
    [Arguments("xylophone", "x")]
    [Arguments("ypsilon", "y")]
    [Arguments("zebra", "z")]
    public void Parses(string src, string match)
            => lexer.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("Zebra")]
    [Arguments("water")]
    [Arguments("{character after z}")]
    public void Does_not_match(string src)
        => lexer.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("[x-z]");
}

public class Match
{
    private readonly Lexer lexer = match(IsDigit);
    private static bool IsDigit(char c, int _) => c is >= '0' and <= '9';

    [Test]
    [Arguments("1 is a number", "1")]
    [Arguments("42!", "42")]
    [Arguments("17", "17")]
    public void Parses(string src, string match)
        => lexer.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("not starting with 42")]
    public void Does_not_match(string src)
        => lexer.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("match(IsDigit)");
}

public class Regex
{
    private readonly Lexer lexer = reg("[x-z]+");

    [Test]
    [Arguments("x", "x")]
    [Arguments("x as first", "x")]
    [Arguments("y as first", "y")]
    [Arguments("z as first", "z")]
    [Arguments("xxxyzzy as first", "xxxyzzy")]
    public void Parses(string src, string match)
        => lexer.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("not starting with x or y or z")]
    public void Does_not_match(string src)
        => lexer.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("regex([x-z]+)");
}

public class Line
{
    [Test]
    [Arguments("some text\n", /*...*/ "some text")]
    [Arguments("some text\r\n", /*.*/ "some text")]
    [Arguments("some text \n", /*..*/ "some text ")]
    public void Parses(string src, string match)
        => line().Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("\n")]
    [Arguments("\r\n")]
    public void Does_not_match(string src)
        => line().Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => line().ToString().Should().Be("line()");
}

public class LineComment
{
    private readonly Lexer lexer = line_comment("//");

    [Test]
    [Arguments("//", "//")]
    [Arguments("// some comment\n", "// some comment")]
    [Arguments("// some comment\r\n", "// some comment")]
    [Arguments("// some comment \n", "// some comment ")]
    public void Parses(string src, string match)
        => lexer.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("/ not starting with //")]
    public void Does_not_match(string src)
        => lexer.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("line_comment(//)");
}

public class Optional
{
    private readonly Lexer lexer = str("abc").optional;

    [Test]
    [Arguments("", "")]
    [Arguments("abc", "abc")]
    [Arguments("abcefdg", "abc")]
    [Arguments("abc ", "abc")]
    [Arguments("xyz", "")]
    public void Matches(string src, string match)
        => lexer.Should().Match(match, from: src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("str(abc)?");

    [Test]
    public void Optional_lexer_matches_empty_string()
        => ((object)lexer.optional).Should().BeSameAs(lexer);
}

public class Choice
{
    private readonly Lexer lexer = ch('x') | str("42") | ch('?');

    [Test]
    [Arguments("x42", "x")]
    [Arguments("x42 as first", "x")]
    [Arguments("42", "42")]
    [Arguments("?", "?")]
    public void Parses(string src, string match)
        => lexer.Should().Match(match, from: src);

    [Test]
    [Arguments("")]
    [Arguments("wxyz as first")]
    public void Does_not_match(string src)
        => lexer.Should().NotMatch(src);

    [Test]
    public void Has_debug_display() => lexer.ToString().Should().Be("(ch(x) | str(42) | ch(?))");
}
