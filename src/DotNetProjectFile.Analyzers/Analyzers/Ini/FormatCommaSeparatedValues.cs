using DotNetProjectFile.Ini;
using Microsoft.CodeAnalysis.Text;
using static DotNetProjectFile.Ini.IniFileParser;

namespace DotNetProjectFile.Analyzers.Ini;

/// <summary>
/// Implements <see cref="Rule.Ini.RemoveTrailingComma"/> and
/// <see cref="Rule.Ini.RemoveSpaceAfterComma"/>.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class FormatCommaSeparatedValues()
    : IniFileAnalyzer(Rule.Ini.RemoveTrailingComma, Rule.Ini.RemoveSpaceAfterComma)
{
    /// <inheritdoc />
    public override ImmutableArray<AnalyzerType> ApplicableTo => IniFileTypes.All;

    /// <inheritdoc />
    protected override void Register(IniFileAnalysisContext context)
    {
        foreach (var entry in context.File.Entries.Where(entry => !IsFreeText(entry.Key)))
        {
            if (entry.Value is { Text: { Length: >= 1 } text } value
                && value.Tokens.FirstOrNone(token => token.Kind is Kind.ValueToken) is { } valueToken)
            {
                Report(text, valueToken.End - text.Length, context);
            }
        }
    }

    private static bool IsFreeText(IniKey? key) => key?.Text.IsMatch("file_header_template") is true;

    private static void Report(string text, int start, IniFileAnalysisContext context)
    {
        var pos = -1;

        while (++pos < text.Length)
        {
            if (text[pos] is not ',') continue;

            var end = pos + 1;

            while (end < text.Length && text[end] is ' ' or '\t') end++;

            if (end == text.Length)
            {
                if (end == pos + 1)
                {
                    context.ReportDiagnostic(Rule.Ini.RemoveTrailingComma, context.File, Span(pos, 1));
                }
            }
            else if (end > pos + 1)
            {
                context.ReportDiagnostic(Rule.Ini.RemoveSpaceAfterComma, context.File, Span(pos + 1, end - pos - 1));
            }
            pos = end - 1;
        }

        LinePositionSpan Span(int pos, int length)
            => context.File.Spans[new TextSpan(start + pos, length)];
    }
}
