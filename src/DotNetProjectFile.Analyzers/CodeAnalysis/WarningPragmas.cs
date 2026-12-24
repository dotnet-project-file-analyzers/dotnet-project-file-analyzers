namespace DotNetProjectFile.CodeAnalysis;

/// <summary>Represents a fixed set of #pragma warning's for a MS Build project file.</summary>
[DebuggerDisplay("Count = {Count}")]
public readonly struct WarningPragmas(IReadOnlyCollection<WarningPragma> warnings) : IReadOnlyCollection<WarningPragma>
{
    /// <summary>No warning pragma's.</summary>
    public static readonly WarningPragmas None = new([]);

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    private readonly IReadOnlyCollection<WarningPragma> Warnings = warnings;

    /// <inheritdoc />
    public int Count => Warnings.Count;

    /// <summary>Returns true if the requested diagnostic is disabled at the given location.</summary>
    public bool IsDisabled(string diagnosticId, Location location) => Warnings.FirstOrDefault(w
        => w.DiagnosticId == diagnosticId
        && w.Location.SourceSpan.Start < location.SourceSpan.Start).IsDisabled;

    public static WarningPragmas New<TProjectFile>(TProjectFile project) where TProjectFile : ProjectFile, XmlAnalysisNode => new(
    [
        .. project.Element
        .DescendantNodes()
        .OfType<XComment>()
        .Select(c => WarningPragma.New(c, project))
        .OfType<WarningPragma>()
        .OrderByDescending(p => p.Location.SourceSpan.Start),
    ]);

    /// <inheritdoc />
    public IEnumerator<WarningPragma> GetEnumerator() => Warnings.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
