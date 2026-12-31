using DotNetProjectFile.Ini;
using Grammr;

namespace DotNetProjectFile.Analyzers.Ini;

/// <summary>Implements <see cref="Rule.Ini.DefineSectionsOnce"/>.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class DefineSectionsOnce() : IniFileAnalyzer(Rule.Ini.DefineSectionsOnce)
{
    /// <inheritdoc />
    public override ImmutableArray<AnalyzerType> ApplicableTo { get; } = [AnalyzerType.INI, AnalyzerType.EditorConfig];

    /// <inheritdoc />
    protected override void Register(IniFileAnalysisContext context)
    {
        var sections = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var section in context.File.Sections)
        {
            if (section.Header is not { Text.Length: > 0 } header
                || header.Tokens.HasNoneOfKind(IniFileParser.Kind.HeaderEnd)
                || header.Tokens.TryOfKind(IniFileParser.Kind.Unparsable) is not null) continue;

            var line = header.LinePositionSpan.Start.Line;
            if (!sections.TryGetValue(header.Text, out var first))
            {
                sections[header.Text] = line + 1;
                continue;
            }

            // A comment directly above the repeated header can explain an intentional override.
            if (context.File.Text.Lines[line - 1].ToString().TrimStart() is ['#' or ';', ..]) continue;

            var name = header.Tokens.OfKind(IniFileParser.Kind.HeaderText);
            context.ReportDiagnostic(Descriptor, context.File, header.Spans[name], header.Text, first);
        }
    }
}
