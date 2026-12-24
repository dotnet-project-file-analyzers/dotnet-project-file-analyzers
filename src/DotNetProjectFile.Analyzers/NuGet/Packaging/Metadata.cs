using System.Xml.Serialization;

namespace DotNetProjectFile.NuGet.Packaging;

public sealed record Metadata
{
    [PrimitiveRequired]
    [XmlElement("id")]
    public string? Id { get; init; }

    [XmlElement("version")]
    public string? Version { get; init; }

    [XmlElement("license")]
    public MetadataLicense? License { get; init; }

    [XmlElement("licenseUrl")]
    public string? LicenseUrl { get; init; }

    [XmlElement("developmentDependency")]
    public bool? DevelopmentDependency { get; init; }

    [XmlElement("dependencies")]
    public NuspecDependencies? Dependencies { get; init; }
}
