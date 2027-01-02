namespace DotNetProjectFile.MsBuild;

/// <summary>
/// MSBuild property that indicates whether the project should be packed as a .NET tool.
/// </summary>
/// <remarks>
/// This property is only applicable to projects with an <c>OutputType</c> of <c>Exe</c>.
/// </remarks>
public sealed class PackAsTool(XElement element, Node parent, MsBuildProject project)
    : Node<bool?>(element, parent, project);
