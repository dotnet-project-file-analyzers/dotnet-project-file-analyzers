namespace DotNetProjectFile.MsBuild;

public sealed class RepositoryType(XElement element, Node parent, MsBuildProject project)
    : Node(element, parent, project);
