using DotNetProjectFile.Ini;
using Microsoft.CodeAnalysis.Text;
using System.Xml;

namespace DotNetProjectFile.MsBuild;

public sealed partial class MsBuildProject : Node, ProjectFile
{
    private MsBuildProject(IOFile path, AnalyzerType type, SourceText text, ProjectFiles projectFiles, AdditionalText? additionalText)
        : this(path, type, text, XDocument.Parse(text.ToString(), LoadOptions), projectFiles, additionalText)
    {
    }

    private MsBuildProject(IOFile path, AnalyzerType type, SourceText text, XDocument document, ProjectFiles projectFiles, AdditionalText? additionalText)
        : base(document.Root, null, null)
    {
        Path = path;
        Text = text;
        ProjectFiles = projectFiles;
        AdditionalText = additionalText;
        WarningPragmas = WarningPragmas.New(this);
        FileType = type;
        Language = Language.Parse(path.Extension);
    }

    public Json.JsonFile? GlobalJson => Path.Directory
        .AncestorsAndSelf()
        .Select(dir => ProjectFiles.JsonFile(dir.File("global.json")))
        .OfType<Json.JsonFile>()
        .FirstOrDefault();

    public MsBuildProject? DirectoryBuildProps => Path.Directory
        .AncestorsAndSelf()
        .Select(dir => ProjectFiles.MsBuildProject(dir.File("Directory.Build.props")))
        .OfType<MsBuildProject>()
        .FirstOrDefault();

    public MsBuildProject? DirectoryBuildTargets => Path.Directory
       .AncestorsAndSelf()
       .Select(dir => ProjectFiles.MsBuildProject(dir.File("Directory.Build.targets")))
       .OfType<MsBuildProject>()
       .FirstOrDefault();

    public MsBuildProject? DirectoryPackagesProps => Path.Directory
        .AncestorsAndSelf()
        .Select(dir => ProjectFiles.MsBuildProject(dir.File("Directory.Packages.props")))
        .OfType<MsBuildProject>()
        .FirstOrDefault();

    public AdditionalText? AdditionalText { get; }

    /// <summary>Indicates if we are dealing with a legacy (pre 2014) project file.</summary>
    public bool IsLegacy => Element.Name.NamespaceName is { Length: > 0 };

    /// <summary>Returns true if any import is failing.</summary>
    public bool HasFailingImport => Imports.Any(i => i.Value is not { HasFailingImport: false });

    /// <summary>Gets the SDK (attribute) if specified.</summary>
    public string? Sdk => Attribute();

    /// <summary>Gets the local name `Project`.</summary>
    public override string LocalName => "Project";

    public IOFile Path { get; }

    public AnalyzerType FileType { get; }

    public Language Language { get; }

    public SourceText Text { get; }

    internal ProjectFiles ProjectFiles { get; }

    public Nodes<Import> Imports => new(Children);

    public Nodes<PropertyGroup> PropertyGroups => new(DescendantsAndSelf());

    public Nodes<ItemGroup> ItemGroups => new(DescendantsAndSelf());

    public WarningPragmas WarningPragmas { get; }

    public IEnumerable<IniFile> EditorConfigs()
        => Path.Directory.AncestorsAndSelf()
        .Select(dir => ProjectFiles.IniFile(dir.File(".editorconfig")))
        .OfType<IniFile>()
        .TakeUntil(config => config.IsRoot);

    /// <summary>Loops through all imports and self.</summary>
    /// <remarks>
    /// Should only be used to register project files. In other cases
    /// <see cref="Walk()" /> and <see cref="WalkBackward()"/> should be used.
    /// </remarks>
    public IEnumerable<MsBuildProject> ImportsAndSelf()
        => Walk().OfType<MsBuildProject>().Distinct();

    /// <summary>Gets Directory.Build.targets, self, Directory.Packages.props, and Directory.Build.props).</summary>
    /// <remarks>
    /// If the *.props are null, or higher in the type hierarchy they are skipped.
    /// </remarks>
    private IEnumerable<MsBuildProject> SelfAndDirectoryProps()
    {
        if (DirectoryBuildTargets is { } targets && FileType < AnalyzerType.DirectoryBuildTargets)
        {
            yield return targets;
        }

        yield return this;

        if (DirectoryPackagesProps is { } pack && FileType < AnalyzerType.DirectoryPackagesProps)
        {
            yield return pack;
        }

        if (DirectoryBuildProps is { } props && FileType < AnalyzerType.DirectoryBuildProps)
        {
            yield return props;
        }
    }

    /// <summary>Loads an MSBuild project from file.</summary>
    /// <remarks>
    /// Returns null if the files does not contain valid XML.
    /// </remarks>
    [Pure]
    public static MsBuildProject? Load(IOFile file, ProjectFiles projects)
    {
        try
        {
            return AnalyzerTypes.MsBuild(file) is { } type
                ? new(
                    type: type,
                    path: file,
                    text: file.SourceText(),
                    projectFiles: projects,
                    additionalText: null)
                : null;
        }
        catch (XmlException)
        {
            return null;
        }
    }

    /// <summary>Loads an MSBuild project from file.</summary>
    /// <remarks>
    /// Returns null if the files does not contain valid XML.
    /// </remarks>
    [Pure]
    public static MsBuildProject? Load(AnalyzerType type, AdditionalText additional, ProjectFiles projects)
    {
        try
        {
            return additional.GetText() is { } text
                ? new(
                    type: type,
                    path: additional.Location,
                    text: text,
                    projectFiles: projects,
                    additionalText: additional)
                : null;
        }
        catch (XmlException)
        {
            return null;
        }
    }

    private static readonly LoadOptions LoadOptions = LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo;
}
