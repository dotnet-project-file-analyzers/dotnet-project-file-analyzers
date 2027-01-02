namespace DotNetProjectFile.MsBuild;

/// <summary>
/// MSBuild property that indicates whether the project should be packed.
/// </summary>
public sealed class IsPackable(XElement element, Node parent, MsBuildProject project)
    : Node<bool?>(element, parent, project);
