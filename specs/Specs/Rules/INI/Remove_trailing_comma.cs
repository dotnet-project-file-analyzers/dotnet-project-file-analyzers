using DotNetProjectFile.Analyzers.Ini;
using DotNetProjectFile.CodeFixes.Ini;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

namespace Rules.INI.Remove_trailing_comma;

public class Reports
{
    [Test]
    public void on_trailing_comma() => new RemoveTrailingComma()
        .ForInlineGlobalconfig("""
        is_global = true

        dotnet_code_quality.CA1822.api_surface = public,private,
        """)
        .HasIssue(
            Issue.WRN("Proj4012", "Remove trailing comma").WithSpan(02, 55, 02, 56));

    [Test]
    public void on_trailing_comma_before_comment_and_whitespace() => new RemoveTrailingComma()
        .ForInlineGlobalconfig("""
        is_global = true

        dotnet_code_quality.CA1822.api_surface = public,private,   # all API surfaces
        """)
        .HasIssue(
            Issue.WRN("Proj4012", "Remove trailing comma").WithSpan(02, 55, 02, 56));

    [Test]
    public void on_trailing_comma_in_ini_file() => new RemoveTrailingComma()
        .ForInlineIni("""
        [section]
        key = public,private,
        """)
        .HasIssue(
            Issue.WRN("Proj4012", "Remove trailing comma").WithSpan(01, 20, 01, 21));
}

public class Guards
{
    [Test]
    public void comma_separated_values_without_trailing_comma() => new RemoveTrailingComma()
        .ForInlineEditorconfig("""
        root = true

        [*.{js,jsx,ts,tsx}]
        dotnet_diagnostic.IDE0001.severity = warning
        dotnet_diagnostic.IDE0002.severity = suggestion
        """)
        .HasNoIssues();

    [Test]
    public void values_without_commas() => new RemoveTrailingComma()
        .ForInlineGlobalconfig("""
        is_global = true

        dotnet_diagnostic.IDE0001.severity = warning
        """)
        .HasNoIssues();
}

public class Fixes
{
    [Test]
    public void trailing_comma() => new RemoveTrailingComma()
        .ForInlineGlobalconfig("""
        is_global = true

        dotnet_code_quality.CA1822.api_surface = public,private,
        """)
        .ForCodeFix(new RemoveTrailingCommaCodeFix())
        .FixesInto(".globalconfig", """
        is_global = true

        dotnet_code_quality.CA1822.api_surface = public,private
        """);

    [Test]
    public void trailing_comma_keeping_whitespace_and_comment() => new RemoveTrailingComma()
        .ForInlineGlobalconfig("""
        is_global = true

        dotnet_code_quality.CA1822.api_surface = public,private,   # all API surfaces
        """)
        .ForCodeFix(new RemoveTrailingCommaCodeFix())
        .FixesInto(".globalconfig", """
        is_global = true

        dotnet_code_quality.CA1822.api_surface = public,private   # all API surfaces
        """);

    [Test]
    public void trailing_comma_in_ini_file() => new RemoveTrailingComma()
        .ForInlineIni("""
        [section]
        key = public,private,
        """)
        .ForCodeFix(new RemoveTrailingCommaCodeFix())
        .FixesInto("inline.ini", """
        [section]
        key = public,private
        """);

    [Test]
    public void trailing_commas_on_multiple_entries() => new RemoveTrailingComma()
        .ForInlineEditorconfig("""
        root = true

        [*.cs]
        dotnet_code_quality.CA1822.api_surface = public,private,
        dotnet_code_quality.CA1062.api_surface = public,
        dotnet_diagnostic.IDE0001.severity = warning
        """)
        .ForCodeFix(new RemoveTrailingCommaCodeFix())
        .FixesInto(".editorconfig", """
        root = true

        [*.cs]
        dotnet_code_quality.CA1822.api_surface = public,private
        dotnet_code_quality.CA1062.api_surface = public
        dotnet_diagnostic.IDE0001.severity = warning
        """);

    [Test]
    public void is_exported_for_additional_and_analyzer_config_documents()
    {
        var export = typeof(RemoveTrailingCommaCodeFix)
            .GetCustomAttributes(typeof(ExportCodeFixProviderAttribute), inherit: false)
            .Cast<ExportCodeFixProviderAttribute>()
            .Should().ContainSingle().Subject;

        export.Languages.Should().BeEquivalentTo(LanguageNames.CSharp, LanguageNames.VisualBasic);
        export.DocumentKinds.Should().BeEquivalentTo(
            nameof(TextDocumentKind.AdditionalDocument),
            nameof(TextDocumentKind.AnalyzerConfigDocument));
    }
}

public class Does_not_fix
{
    [Test]
    public void when_the_diagnostic_does_not_point_to_a_comma() => new RemoveTrailingComma()
        .ForInlineIni("""
        [section]
        key = public,private
        """)
        .ForCodeFix(new RemoveTrailingCommaCodeFix())
        .OffersNoFix("inline.ini", new TextSpan(14, 1));
}
