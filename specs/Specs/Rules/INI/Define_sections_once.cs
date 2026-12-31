using DotNetProjectFile.Analyzers.Ini;

namespace Rules.INI.Define_sections_once;

public class Reports
{
    [Test]
    public void repeated_glob_after_another_section() => new DefineSectionsOnce().ForInlineEditorconfig("""
        root = true

        [*.cs]
        indent_size = 4

        [*.js]
        indent_size = 2

        [*.cs]
        end_of_line = crlf
        """)
        .HasIssue(Issue.WRN("Proj4014", "Section [*.cs] has already been defined at line 3").WithSpan(08, 01, 08, 05));

    [Test]
    public void each_unexplained_repeat_refers_to_the_first_section() => new DefineSectionsOnce().ForInlineIni("""
        [build]
        a = 1
        ; intentional override
        [build]
        a = 2
        [build]
        b = 3
        # comment separated from the header

        [build]
        c = 4
        """)
        .HasIssues(
            Issue.WRN("Proj4014", "Section [build] has already been defined at line 1").WithSpan(05, 01, 05, 06),
            Issue.WRN("Proj4014", "Section [build] has already been defined at line 1").WithSpan(09, 01, 09, 06));
}

public class Guards
{
    [Test]
    public void documented_override() => new DefineSectionsOnce().ForInlineEditorconfig("""
        [*.cs]
        indent_size = 4
        [generated/*]
        indent_size = 2
          # Keep C# files in generated folders at four spaces
        [*.cs]
        indent_size = 4
        """)
        .HasNoIssues();

    [Test]
    public void distinct_globs() => new DefineSectionsOnce().ForInlineEditorconfig("""
        [*.cs]
        indent_size = 4
        [*.CS]
        indent_size = 2
        """)
        .HasNoIssues();

    [Test]
    public void globs_with_a_shared_prefix_before_a_closing_bracket() => new DefineSectionsOnce().ForInlineEditorconfig("""
        [file[01].cs]
        indent_size = 4
        [file[01].js]
        indent_size = 2
        """)
        .HasNoIssues();

    [Test]
    public void malformed_headers() => new DefineSectionsOnce().ForInlineIni("""
        [build
        a = 1
        [build]
        b = 2
        []
        c = 3
        """)
        .HasNoIssues();

    [Test]
    public void global_config_has_its_own_header_rule() => new DefineSectionsOnce().ForInlineGlobalconfig("""
        is_global = true
        [*.cs]
        indent_size = 4
        [*.cs]
        end_of_line = crlf
        """)
        .HasNoIssues();
}
