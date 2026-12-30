using DotNetProjectFile.MsBuild.Conversion;
using System.Runtime.CompilerServices;

namespace DotNetProjectFile.MsBuild;

/// <summary>Accessor to the (compiler visible) MSBuild properties.</summary>
public sealed class MsBuildProps(AnalyzerOptions options)
{
    /// <summary>Gets the MSBuild project file that currently is being build.</summary>
    public string? MSBuildProjectFile => Prop();

    /// <summary>Indicates that transitive dependencies are pinned centrally.</summary>
    public bool? CentralPackageTransitivePinningEnabled => Converts.String<bool>(Prop());

    /// <summary>Indicates if the project is a development dependency.</summary>
    public bool? DevelopmentDependency => Converts.String<bool>(Prop());

    /// <summary>Indicates that the .NET analyzers are enabled.</summary>
    public bool? EnableNETAnalyzers => Converts.String<bool>(Prop());

    /// <summary>Indicates if the project is a packable.</summary>
    public bool? IsPackable => Converts.String<bool>(Prop());

    /// <summary>Indicates if the project is a Microsoft.Testing.Platform application.</summary>
    public bool? IsTestingPlatformApplication => Converts.String<bool>(Prop());

    /// <summary>Indicates if the project is a test project.</summary>
    public bool? IsTestProject => Converts.String<bool>(Prop());

    /// <summary>Indicates that CPM is enabled.</summary>
    public bool? ManagePackageVersionsCentrally => Converts.String<bool>(Prop());

    /// <summary>Creates and enforces NuGet lock file (packages.lock.json).</summary>
    public bool? RestorePackagesWithLockFile => Converts.String<bool>(Prop());

    /// <summary>Indicates that restore is run in locked mode.</summary>
    public bool? RestoreLockedMode => Converts.String<bool>(Prop());

    /// <summary>Gets the .NET CoreSdk version.</summary>
    public SdkVersion NETCoreSdkVersion => SdkVersion.Parse(Prop() ?? string.Empty);

    /// <summary>The Package license expression (such as MIT, etc...).</summary>
    public string? PackageLicenseExpression => Prop();

    /// <summary>The target framework of the current (inner) build.</summary>
    public string? TargetFramework => Prop();

    /// <summary>Indicates that dotnet test uses Microsoft.Testing.Platform (.NET 9 SDK and older).</summary>
    public bool? TestingPlatformDotnetTestSupport => Converts.String<bool>(Prop());

    /// <summary>Gets the value of the MSBuild expression if known.</summary>
    public string? this[MsBuildExpression expression] => expression.HasValue
        ? Prop(expression.Name)
        : null;

    /// <summary>Gets the value of the MSBuild property if known.</summary>
    public string? this[string propertyName] => Prop(propertyName);

    /// <summary>Gets the MS Build property.</summary>
    [Pure]
    private string? Prop([CallerMemberName] string? propertyName = null)
        => Options.AnalyzerConfigOptionsProvider.GlobalOptions
            .TryGetValue($"build_property.{propertyName}", out var value)
                ? value
                : null;

    private readonly AnalyzerOptions Options = options;
}
