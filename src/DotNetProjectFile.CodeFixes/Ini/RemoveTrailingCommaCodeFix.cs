namespace DotNetProjectFile.CodeFixes.Ini;

/// <summary>Fixes <see cref="Rule.Ini.RemoveTrailingComma"/> by removing the trailing comma.</summary>
/// <remarks>
/// The diagnostic is reported on an INI file (.editorconfig, .globalconfig, ...),
/// not on C# source. Therefore, the fix is registered for additional documents,
/// and for analyzer config documents (as the IDE also loads .editorconfig and
/// .globalconfig files as such).
/// </remarks>
[ExportCodeFixProvider(
    LanguageNames.CSharp,
    LanguageNames.VisualBasic,
    Name = nameof(RemoveTrailingCommaCodeFix),
    DocumentKinds = [nameof(TextDocumentKind.AdditionalDocument), nameof(TextDocumentKind.AnalyzerConfigDocument)])]
public sealed class RemoveTrailingCommaCodeFix : CodeFixProvider
{
    private const string Title = "Remove trailing comma";

    /// <inheritdoc />
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [Rule.Ini.RemoveTrailingComma.Id];

    /// <inheritdoc />
    /// <remarks>
    /// Roslyn's fix-all infrastructure only operates on <see cref="Document"/>s,
    /// so fix-all is not supported for additional documents.
    /// </remarks>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc />
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var document = context.TextDocument;
        var text = await document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (CommaSpan(text, diagnostic) is { } span)
            {
                context.RegisterCodeFix(
                    CodeAction.Create(Title, cancellation => RemoveAsync(document, span, cancellation), equivalenceKey: Title),
                    diagnostic);
            }
        }
    }

    /// <summary>Gets the span of the comma, if it is (still) present in the text.</summary>
    private static TextSpan? CommaSpan(SourceText text, Diagnostic diagnostic)
    {
        var span = diagnostic.Location.SourceSpan;
        return span.Length == 1 && span.End <= text.Length && text[span.Start] == ',' ? span : null;
    }

    private static async Task<Solution> RemoveAsync(TextDocument document, TextSpan span, CancellationToken cancellation)
    {
        var text = await document.GetTextAsync(cancellation).ConfigureAwait(false);
        var updated = text.WithChanges(new TextChange(span, string.Empty));
        var solution = document.Project.Solution;

        return document is AnalyzerConfigDocument
            ? solution.WithAnalyzerConfigDocumentText(document.Id, updated)
            : solution.WithAdditionalDocumentText(document.Id, updated);
    }
}
