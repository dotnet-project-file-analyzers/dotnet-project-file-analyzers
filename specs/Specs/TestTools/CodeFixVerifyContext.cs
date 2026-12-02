using CodeAnalysis.TestTools.Contexts;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Specs.TestTools;

/// <summary>
/// Verifies a <see cref="CodeFixProvider"/> on additional documents (project
/// files, INI files, etc.), as <see cref="CodeAnalysis.TestTools"/> only supports
/// code fixes on C# and VB.NET sources.
/// </summary>
internal sealed class CodeFixVerifyContext(ProjectAnalyzerVerifyContext context, CodeFixProvider codeFix)
{
    /// <summary>Protection against code fixes that keep reporting diagnostics.</summary>
    private const int MaxIterations = 32;

    /// <summary>
    /// Applies the code fix (iteratively) to every fixable diagnostic in the
    /// file, and verifies the resulting text.
    /// </summary>
    [AssertionMethod]
    [DebuggerStepThrough, DebuggerHidden]
    public void FixesInto(string fileName, string expected)
        => Run.Sync(() => FixAsync(fileName)).Should().Be(expected.Trim());

    /// <summary>Verifies that no code fix is offered for a diagnostic at the specified span.</summary>
    [AssertionMethod]
    [DebuggerStepThrough, DebuggerHidden]
    public void OffersNoFix(string fileName, TextSpan span)
    {
        var document = Document(context.Project, fileName);
        var text = Run.Sync(() => document.GetTextAsync());
        var descriptor = context.Analyzers
            .SelectMany(a => a.SupportedDiagnostics)
            .First(d => codeFix.FixableDiagnosticIds.Contains(d.Id));

        var location = Location.Create(document.FilePath!, span, text.Lines.GetLinePositionSpan(span));
        var diagnostic = Diagnostic.Create(descriptor, location);

        Run.Sync(() => GetFixesAsync(document, diagnostic)).Should().BeEmpty();
    }

    private async Task<string> FixAsync(string fileName)
    {
        var project = context.Project;
        var documentId = Document(project, fileName).Id;

        for (var iteration = 0; iteration < MaxIterations; iteration++)
        {
            var document = project.GetAdditionalDocument(documentId)!;

            if (await FirstFixableAsync(project, document) is not { } diagnostic)
            {
                return (await document.GetTextAsync()).ToString();
            }

            var fixes = await GetFixesAsync(document, diagnostic);
            fixes.Should().ContainSingle($"one fix should be offered for {diagnostic}");

            var operations = await fixes[0].GetOperationsAsync(CancellationToken.None);
            var solution = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution;
            project = solution.GetProject(project.Id)!;
        }

        throw new InvalidOperationException($"Code fix did not resolve all diagnostics within {MaxIterations} iterations.");
    }

    private async Task<Diagnostic?> FirstFixableAsync(Project project, TextDocument document)
    {
        var analysis = new ProjectAnalyzerVerifyContext(project);

        foreach (var analyzer in context.Analyzers)
        {
            analysis = analysis.Add(analyzer);
        }

        analysis = analysis with
        {
            IgnoredDiagnostics = context.IgnoredDiagnostics,
            MSBuildProperties = context.MSBuildProperties,
        };

        var path = Path.GetFullPath(document.FilePath!);

        return (await analysis.GetDiagnosticsAsync())
            .Where(d => codeFix.FixableDiagnosticIds.Contains(d.Id))
            .Where(d => string.Equals(Path.GetFullPath(d.Location.GetLineSpan().Path), path, StringComparison.OrdinalIgnoreCase))
            .OrderBy(d => d.Location.SourceSpan.Start)
            .FirstOrDefault();
    }

    private async Task<IReadOnlyList<CodeAction>> GetFixesAsync(TextDocument document, Diagnostic diagnostic)
    {
        var fixes = new List<CodeAction>();
        var fixContext = new CodeFixContext(document, diagnostic, (action, _) => fixes.Add(action), CancellationToken.None);
        await codeFix.RegisterCodeFixesAsync(fixContext);
        return fixes;
    }

    private static TextDocument Document(Project project, string fileName)
        => project.AdditionalDocuments.Single(d => string.Equals(Path.GetFileName(d.FilePath), fileName, StringComparison.OrdinalIgnoreCase));
}
