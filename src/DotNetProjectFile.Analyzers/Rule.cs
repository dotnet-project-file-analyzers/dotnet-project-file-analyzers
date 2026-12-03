#pragma warning disable SA1118 // Parameter should not span multiple lines: readability for descriptions.

namespace DotNetProjectFile;

public static partial class Rule
{
    public static DiagnosticDescriptor ProjectFileCouldNotBeLocated => New(
        id: 0001,
        title: "MS Build project file could not be located",
        message: "The project file '{0}' could not be located",
        description: "In order to make these rules work, the project file should be located.",
        tags: ["Configuration"],
        category: Category.Configuration);

    public static DiagnosticDescriptor UpdateLegacyProjects => New(
        id: 0002,
        title: "Upgrade legacy MS Build project files",
        message: "Upgrade legacy MS Build project file",
        description: "MS Build legacy projects are not supported.",
        tags: ["project file", "legacy", "obsolete"],
        category: Category.Obsolete);

    public static DiagnosticDescriptor DefineUsingsExplicit => New(
        id: 0003,
        title: "Define usings explicitly",
        message: "Define usings explicitly",
        description:
            "The included namespaces should be clear. To reduce the statements " +
            "per file, consider global using statements.",
        tags: ["Configuration", "usings", "global"],
        category: Category.Clarity);

    public static DiagnosticDescriptor RunNuGetSecurityAudit => New(
        id: 0004,
        title: "Run NuGet security audits automatically",
        message: "Run NuGet security audits automatically",
        description:
            "To reduce security issues, NuGets security audit should be run on " +
            "every build automatically.",
        tags: ["security", "NuGet", "vulnerability"],
        category: Category.Security);

    public static DiagnosticDescriptor DefinePackageReferenceAssetsAsAttributes => New(
        id: 0005,
        title: "Define package reference assets as attributes",
        message: "Define package reference assets of '{0}' as attributes",
        description:
            "When using the Assets attribute, each asset should be explicitly " +
            "defined as an attribute rather than using child elements.",
        tags: ["Configuration", "clarity"],
        category: Category.Clarity);

    public static DiagnosticDescriptor AddAdditionalFile => New(
        id: 0006,
        title: "Add additional files to improve static code analysis",
        message: "Add '{0}' to the additional files",
        description:
            "By adding additional non-compiling files, those files become " +
            "available in the analyzer context too.",
        tags: ["code analysis"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor RemoveEmptyNodes => New(
        id: 0007,
        title: "Remove empty nodes",
        message: "Remove empty {0} node",
        description: "Empty nodes only add noise, as they contain no information.",
        tags: ["noise"],
        category: Category.Noise);

    public static DiagnosticDescriptor RemoveFolderNodes => New(
        id: 0008,
        title: "Remove folder nodes",
        message: "Remove folder node '{0}'",
        description:
            "Folders nodes only add noise. They are leftovers of directories " +
            "created in the IDE, without adding an actual file to it.",
        tags: ["noise"],
        category: Category.Noise);

    public static DiagnosticDescriptor DefineSingleTargetFramework => New(
        id: 0009,
        title: "Use the <TargetFramework> node for a single target framework",
        message: "Use the <TargetFramework> node instead",
        description:
            "To prevent confusion, only use the <TargetFrameworks> node when " +
            "there are multiple target frameworks.",
        tags: ["target framework", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor DefineOutputType => New(
        id: 0010,
        title: "Define the project output type explicitly",
        message: "Define the <OutputType> node explicitly",
        description:
            "To prevent confusion, explicitly define the OutputType " +
            "as 'Library', 'Exe', 'WinExe' or 'Module'.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor DefinePropertiesOnce => New(
        id: 0011,
        title: "Define properties once",
        message: "Property <{0}> has been already defined",
        description: "MS Build will only select one value of a property.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor ReassignPropertiesWithDifferentValue => New(
        id: 0012,
        title: "Reassign properties with a different value",
        message: "Property <{0}> has been previously defined with the same value",
        description: "Reassigning a property with the same value is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor IncludePackageReferencesOnce => New(
        id: 0013,
        title: "Include package references only once",
        message: "Package '{0}' is already referenced",
        description: "Including package references twice is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor IncludeProjectReferencesOnce => New(
        id: 0014,
        title: "Include project references only once",
        message: "Project '{0}' is already referenced",
        description: "Including project references twice is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor OrderPackageReferencesAlphabetically => New(
        id: 0015,
        title: "Order package references alphabetically",
        message: "Package '{0}' is not ordered alphabetically and should appear before '{1}'",
        description: "Not ordering package references alphabetically is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor OrderProjectReferencesAlphabetically => New(
        id: 0016,
        title: "Order project references alphabetically",
        message: "Project '{0}' is not ordered alphabetically and should appear before '{1}'",
        description: "Not ordering project references alphabetically is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor StaticAliasUsingNotSupported => New(
        id: 0017,
        title: "Can't create alias for static using directive",
        message: "Using directive for '{0}' can not be both an alias and static",
        description: "Using directives can not be both static and an alias.",
        tags: ["Bug", "Code Generation"],
        category: Category.Bug,
        severity: DiagnosticSeverity.Error);

    public static DiagnosticDescriptor OrderUsingDirectivesByType => New(
        id: 0018,
        title: "Order using directives by type",
        message: "{0} directive for '{1}' should appear before {2} directive for '{3}'",
        description: "Not ordering using directives by type is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor OrderUsingDirectivesAlphabetically => New(
        id: 0019,
        title: "Order using directives alphabetically",
        message: "{0} directive '{1}' is not ordered alphabetically and should appear before '{2}'",
        description: "Not ordering using directives alphabetically is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor ItemGroupShouldBeUniform => New(
        id: 0020,
        title: "Item group should only contain nodes of a single type",
        message: "<ItemGroup> should only contain nodes of a single type",
        description: "Mixing nodes of different types in a single <ItemGroup> is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor BuildActionsShouldHaveSingleTask => New(
        id: 0021,
        title: "Build actions should have a single task",
        message: "The <{0}> defines multiple tasks",
        description:
            "For readability, a build action should define only one task.",
        tags: ["Readability"],
        category: Category.Clarity);

    public static DiagnosticDescriptor BuildActionIncludeShouldExist => New(
        id: 0022,
        title: "Build action includes should exist",
        message: "The Include '{0}' of <{1}> does not {2}",
        description:
            "Build action include statements that do not include any file, are most " +
            "likely a left over, or a bug.",
        tags: [],
        category: Category.Noise);

    public static DiagnosticDescriptor UseForwardSlashesInPaths => New(
        id: 0023,
        title: "Use forward slashes in paths",
        message: "<{0}> contains backward slashes",
        description:
            "The use of forward slashes is preferred as they work both for UNIX and" +
            "Windows. This is not true for backward slashes.",
        tags: ["UNIX", "Windows", "IO"],
        category: Category.Reliability);

    public static DiagnosticDescriptor OrderPackageVersionsAlphabetically => New(
        id: 0024,
        title: "Order package versions alphabetically",
        message: "Package version for '{0}' is not ordered alphabetically and should appear before '{1}'",
        description: "Not ordering package versions alphabetically is considered noise.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor MigrateFromRulesetToGlobalConfigFile => New(
        id: 0025,
        title: "Migrate from ruleset file to .globalconfig file",
        message: "Migrate ruleset '{0}' to a .globalconfig file",
        description:
            "XML based ruleset files are defacto deprecated. Ruleset can be " +
            "automatically converted using Microsoft.CodeAnalysis.RulesetToEditorconfigConverter.",
        tags: ["Configuration", "readability"],
        category: Category.Obsolete);

    public static DiagnosticDescriptor RemoveIncludeAssetsWhenRedundant => New(
        id: 0026,
        title: "Remove IncludeAssets when redundant",
        message: "Remove {0} as it is redundant when all assets are private",
        description: "When all assets are private, none of them will be included.",
        tags: ["redundant"],
        category: Category.Noise);

    public static DiagnosticDescriptor OverrideTargetFrameworksWithTargetFrameworks => New(
        id: 0027,
        title: "Override <TargetFrameworks> with <TargetFramework>",
        message: "This <TargetFramework> will be ignored due to the earlier use of <TargetFrameworks>",
        description:
            "The <TargetFrameworks> node precedes <TargetFramework>. Hence, " +
            "once the first has been used, the use of the latter has no effect.",
        tags: ["TFM"],
        category: Category.Bug);

    public static DiagnosticDescriptor DefineConditionsOnLevel1 => New(
        id: 0028,
        title: "Define conditions on level 1",
        message: "Move the condition to the parent <{0}>",
        description:
            "Both to keep lines short, and to group configuration that is bound " +
            "to some constraints, it is best to define conditions on level 1.",
        tags: ["conditions"],
        category: Category.Reliability);

    public static DiagnosticDescriptor UseInCSharpContextOnly => New(
        id: 0029,
        title: "Use C# specific properties only when applicable",
        message: "The property <{0}> is only applicable when using C# and can therefore be removed",
        description:
            "Properties only applicable to C# are noise when none of " +
            "the involved targets is a C# target.",
        tags: ["noise"],
        category: Category.Noise);

    public static DiagnosticDescriptor UseInVBContextOnly => New(
        id: 0030,
        title: "Use VB.NET specific properties only when applicable",
        message: "The property <{0}> is only applicable when using VB.NET and can therefore be removed",
        description:
            "Properties only applicable to VB.NET are noise when none of " +
            "the involved targets is a VB.NET target.",
        tags: ["noise"],
        category: Category.Noise);

    public static DiagnosticDescriptor AdoptPreferredCasing => New(
        id: 0031,
        title: "Adopt preferred casing of nodes",
        message: "The node <{0}> has a different casing than the preferred one <{1}>",
        description:
            "MS Build is (mostly) case-insensitive. To prevent issues, however, " +
            "it is preferred to use the same casing consistently.",
        tags: ["clarity", "casing"],
        category: Category.Clarity);

    public static DiagnosticDescriptor MigrateAwayFromBinaryFormatter => New(
        id: 0032,
        title: "Migrate away from BinaryFormatter",
        message: "Migrate away from BinaryFormatter and do not enable <{0}>",
        description:
            "Microsoft strongly recommends that you investigate options to stop " +
            "using BinaryFormatter due to the associated security risks.",
        tags: ["Bug", "Security", "Vulnerability"],
        category: Category.Security);

    public static DiagnosticDescriptor ProjectReferenceIncludeShouldExist => New(
        id: 0033,
        title: "Project reference includes should exist",
        message: "The Include '{0}' of <ProjectReference> does not exist",
        description:
            "Project reference include statements that do not include any file, are most likely bugs.",
        tags: ["dependencies", "dependency"],
        category: Category.Bug);

    public static DiagnosticDescriptor UnresolvableImport => New(
        id: 0034,
        title: "Import statement could not be resolved",
        message: "The <Import> '{0}' could not be resolved by the analyzer",
        description: "The .NET project file analyzer can (unfortunately) not resolve all import statements.",
        tags: ["limitation"],
        category: Category.Bug);

    public static DiagnosticDescriptor RemoveDeprecatedRestoreProjectStyle => New(
        id: 0035,
        title: "Remove deprecated RestoreProjectStyle property",
        message: "Remove the <RestoreProjectStyle> property",
        description:
            "The <RestoreProjectStyle> was once introduced to mitigate third-party " +
            "references using a packages.config file. This practice has been " +
            "deprecated for a very long time now.",
        tags: ["legacy", "conversion", "packages.config"],
        category: Category.Noise);

    public static DiagnosticDescriptor RemoveNoneWhenRedundant => New(
        id: 0036,
        title: "Remove None when redundant",
        message: "Remove <None> as it is redundant",
        description: "Removing a <None> node has no effect on the build process, and is considered redundant.",
        tags: ["redundant"],
        category: Category.Noise);

    public static DiagnosticDescriptor ExcludeRuntimeWhenAllAssetsArePrivate => New(
        id: 0037,
        title: "Exclude runtime when all assets are private",
        message: "ExcludeAssets should contain runtime when PrivateAssets=\"all\"",
        description:
            "When a package reference has private assets, runtime should at least be " +
            "marked as excluded. By doing so, it prevents unintended references " +
            "to its code that would lead to runtime issues.",
        tags: ["bug"],
        category: Category.Bug,
        isEnabled: false);

    public static DiagnosticDescriptor FullySpecifyNoWarnRuleIds => New(
        id: 0038,
        title: "Fully specify NoWarn rule IDs",
        message: "Fully specify rule ID '{0}' by adding its prefix",
        description:
            "Disabling a rule by only its numeric part is harder to understand " +
            "and can lead to unintentionally excluding mulitiple rules at once.",
        tags: ["ruleID"],
        category: Category.Clarity);

    public static DiagnosticDescriptor TreatWarningsAsWarnings => New(
        id: 0039,
        title: "Treat all warnings as errors is considered a bad practice",
        message: "Treat all warnings as errors is considered a bad practice",
        description:
            "How tempting this may feel to treat all warnings as errors, there " +
            "are objections to consider. Because such a policy might be " +
            "counterproductive.",
        tags: ["error", "warning", "TreatWarningsAsErrors"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor RunNuGetSecurityAuditsOnAll => New(
        id: 0040,
        title: "Run NuGet security audits on transitive dependencies too",
        message: "Set <NuGetAuditMode> to all",
        description:
            "By default (until .NET 10) nuget audits are not run on transitive dependencies.",
        tags: ["security", "NuGet", "vulnerability"],
        category: Category.Security);

    public static DiagnosticDescriptor NuGetSecurityAuditShouldReportModerateAndUp => New(
        id: 0041,
        title: "NuGet security audits should report on moderate issues at minimum",
        message: "Set <NugetAuditLevel> to low or moderate",
        description:
            "Security audit issues with severity moderate, high and critical " +
            "should not be ignored.",
        tags: ["security", "NuGet", "vulnerability"],
        category: Category.Security);

    public static DiagnosticDescriptor EnableContinuousIntegrationBuild => New(
        id: 0042,
        title: "Enable <ContinuousIntegrationBuild> when running in CI pipeline",
        message: "Define the <ContinuousIntegrationBuild> node with value 'true' when running in CI pipeline",
        description:
            "Setting ContinuousIntegrationBuild to true ensures (file) paths are normalized " +
            "and futhermore can help other external tools with detecting whether or not a build " +
            "is being performed in a continuous integration (CI) pipeline, such as for Proj0044.",
        tags: ["security", "NuGet", "vulnerability"],
        category: Category.Security);

    public static DiagnosticDescriptor UseLockFiles => New(
        id: 0043,
        title: "Use lock files",
        message: "Define the <RestorePackagesWithLockFile> node with value 'true'",
        description:
            "By default, the package versions specified by either the PackageReference or PackageVersion " +
            "are used as constraints for which dependency versions are allowed to be used when building the project. " +
            "This means that the resolved package versions might change over time, " +
            "leading to non-reproducible builds or security issues. " +
            "In order to prevent these issues, it is advisable to enable " +
            ".NET's lock files when building your production code. " +
            "This requires setting the RestorePackagesWithLockFile property to true, " +
            "and ensuring that locked mode is enabled when building for production.",
        tags: ["security", "NuGet", "vulnerability"],
        category: Category.Security);

    public static DiagnosticDescriptor EnableRestoreLockedMode => New(
        id: 0044,
        title: "Enable <RestoreLockedMode> when <ContinuousIntegrationBuild> is enabled",
        message: "Define the <RestoreLockedMode> node with value 'true' when <ContinuousIntegrationBuild> is enabled",
        description:
            "In order to ensure dotnet restore is not allowed to implicitly upgrade " +
            "package versions that are specified in the lock file. It is necessary to enable \"locked mode\". " +
            "The recommended way of enabling locked mode is to conditionally set the RestoreLockedMode property to true, " +
            "if the ContinuousIntegrationBuild is set to true. " +
            "This is under the assumption that there is a dynamic way in place that ensures " +
            "ContinuousIntegrationBuild is set to true in CI pipelines.",
        tags: ["security", "NuGet", "vulnerability"],
        category: Category.Security);

    public static DiagnosticDescriptor ConventionBasedMsBuildFilesNamesShouldHaveCorrectCasing => New(
        id: 0045,
        title: "Convention-based MSBuild file names should use correct casing",
        message: "The file {0} should be named {1}",
        description:
            "Some MSBuild files have a certain role during the build based on " +
            "a naming convention. Although MSBuild is mostly case-insensitive, " +
            "having different casing might cause issues.",
        tags: ["casing", "convention"],
        category: Category.Bug);

    public static DiagnosticDescriptor UpdateShouldChangeState => New(
        id: 0046,
        title: "Update statements should change state",
        message: "Update statement does not change anything",
        description:
            "MSBuild items can be updated. Such an update should also change " +
            "its state via an attribute or child element.",
        tags: ["Update", "Build"],
        category: Category.Clarity);

    public static DiagnosticDescriptor LabelItemGroupsThatRemoveCompilationItems => New(
        id: 0047,
        title: "Label item groups that remove compilation items",
        message: "Add a label to this group as it removes items from compilation",
        description:
            "To ensure compilation item removal is intentional, <ItemGroup>'s " +
            "containing <Remove> nodes should be labeled.",
        tags: ["Compile", "Build"],
        category: Category.Clarity);

    public static DiagnosticDescriptor LanguageVersionShouldBeExplicitVersionNumber => New(
        id: 0048,
        title: "Language version should be set to an explicit version number",
        message: "Define <LangVersion> with an explicit version number",
        description:
            "To ensure the language version used by the compiler " +
            "is not unintentionally changed, it is advised to define " +
            "the `<LangVersion>` node with an explicit version number.",
        tags: ["Compile", "Build"],
        category: Category.Reliability);

    public static DiagnosticDescriptor PreferLatestLanguageVersion => New(
       id: 0049,
       title: "Prefer the latest released language version",
       message: "Use <LangVersion>{0}</LangVersion> supported by the .NET {1} SDK",
       description:
           "To benefit from the latest language features, use the latest " +
           "released version of the language.",
       tags: ["Compile", "Build"],
       category: Category.Reliability);

    public static DiagnosticDescriptor EnforceCodeStyleInBuilds => New(
        id: 0050,
        title: "Enforce code-style in builds",
        message: "Set <EnforceCodeStyleInBuild> to 'true'",
        description:
            "Roslyn's code-style rules are only run during a build when <EnforceCodeStyleInBuild> " +
            "is set to true. Otherwise the rules are only triggered when using Visual Studio.",
        tags: ["configuration", "analyzers", "code style"],
        category: Category.Configuration);

    public static DiagnosticDescriptor ProjectReferenceMustBeCaseConsistent => New(
        id: 0051,
        title: "Project reference must be case-consistent with the file system",
        message: "The casing of '{0}' of differs from the file '{1}' on disk",
        description:
            "Project references must maintain case-consistency with the file " +
            "system. Because UNIX - like systems treat casing as significant, " +
            "Include paths must be an exact match to avoid issues during cross - " +
            "platform builds.",
        tags: ["dependencies", "dependency", "file system", "UNIX", "case-consistent"],
        category: Category.Bug);

    public static DiagnosticDescriptor PreferAttributesOverElements => New(
        id: 0052,
        title: "Prefer attributes over elements",
        message: "Consider <{0}> as an attribute",
        description: "Attributes are more concise and readable than elements for (simple) values.",
        tags: ["Clarity", "Readability"],
        category: Category.Formatting);

    public static DiagnosticDescriptor RunAnalyzersDuringBuild => New(
        id: 0053,
        title: "Run analyzers during build",
        message: "Run analyzers during build",
        description: "Diagnostic analyzers give important feedback that should not be ignored.",
        tags: ["MSBuild", "analyzers"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor AvoidChangingCompilerTools => New(
        id: 0054,
        title: "Avoid changing compiler tools",
        message: "Remove <{0}>",
        description:
            "Changing compiler tools can lead to unexpected behavior. Do not " +
            "override the compiler tools within MSBuild files.",
        tags: ["MSBuild", "compiler"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor EnableNullabilityCSharp => New(
       id: 0055,
       title: "Enable nullability analysis for C#",
       message: "Enable nullability analysis",
       description:
           "Nullability analysis can help prevent NullReferenceExceptions " +
           "by identifying potential null-safety issues at compile time.",
       tags: ["MSBuild", "compiler"],
       category: Category.CodeQuality);

    public static DiagnosticDescriptor EnableNullabilityFSharp => New(
       id: 0056,
       title: "Enable nullability analysis for F#",
       message: "Enable nullability analysis",
       description:
           "Nullability analysis can help prevent null-safety issues " +
           "by identifying potential null values at compile time.",
       tags: ["MSBuild", "compiler"],
       category: Category.CodeQuality);

    public static DiagnosticDescriptor KeepPathsPortable => New(
        id: 0057,
        title: "Keep paths portable",
        message: "Make '{0}' a relative path",
        description:
            "?",
        tags: ["MSBuild", "CI/CD"],
        category: Category.Configuration);

    public static DiagnosticDescriptor RemoveLegacyNodes => New(
        id: 0058,
        title: "Remove legacy project nodes",
        message: "Remove the legacy {0} node",
        description:
            "Project files that predate the .NET SDK contain nodes that are " +
            "not used by the SDK should be removed to reduce noise.",
        tags: ["MSBuild", "Legacy"],
        category: Category.Noise);

    public static DiagnosticDescriptor DefineIsPackable => New(
        id: 0200,
        title: "Define the project packability explicitly",
        message: "Define the <IsPackable> node explicitly",
        description:
            "To prevent confusion, explicitly define the " +
            "<IsPackable> node.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor DefineVersion => New(
        id: 0201,
        title: "Define the project version explicitly",
        message: "Define the <Version> or <VersionPrefix> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <Version> or <VersionPrefix> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Reliability);

    public static DiagnosticDescriptor DefineDescription => New(
        id: 0202,
        title: "Define the project description explicitly",
        message: "Define the <Description> or <PackageDescription> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, explicitly define " +
            "the <Description> or <PackageDescription> node or disable package " +
            "generation by defining the <IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineAuthors => New(
        id: 0203,
        title: "Define the project authors explicitly",
        message: "Define the <Authors> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <Authors> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineTags => New(
        id: 0204,
        title: "Define the project tags explicitly",
        message: "Define the <PackageTags> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <PackageTags> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineRepositoryUrl => New(
        id: 0205,
        title: "Define the project repository URL explicitly",
        message: "Define the <RepositoryUrl> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <RepositoryUrl> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineUrl => New(
        id: 0206,
        title: "Define the project URL explicitly",
        message: "Define the <PackageProjectUrl> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <PackageProjectUrl> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineCopyright => New(
        id: 0207,
        title: "Define the project copyright explicitly",
        message: "Define the <Copyright> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <Copyright> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineReleaseNotes => New(
        id: 0208,
        title: "Define the project release notes explicitly",
        message: "Define the <PackageReleaseNotes> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <PackageReleaseNotes> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineReadmeFile => New(
        id: 0209,
        title: "Define the project readme file explicitly",
        message: "Define the <PackageReadmeFile> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <PackageReadmeFile> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineLicense => New(
        id: 0210,
        title: "Define the project license expression explicitly",
        message: "Define the <PackageLicenseExpression> or <PackageLicenseFile> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages " +
            "and for maximum compatibility with external tools, " +
            "explicitly define the <PackageLicenseExpression> " +
            "or <PackageLicenseFile>` node. Alternatively " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor AvoidLicenseUrl => New(
        id: 0211,
        title: "Avoid using deprecated license definition",
        message: "Replace deprecated <PackageLicenseUrl> with <PackageLicenseExpression> or <PackageLicenseFile> node",
        description:
            "The <PackageLicenseUrl> node has been deprecated " +
            "and should be replaced by either the " +
            "<PackageLicenseExpression> or the <PackageLicenseFile> node.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Obsolete);

    public static DiagnosticDescriptor DefineIcon => New(
        id: 0212,
        title: "Define the project icon file explicitly",
        message: "Define the <PackageIcon> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages " +
            "and for maximum compatibility with external tools, " +
            "explicitly define the <PackageIcon> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineIconUrl => New(
        id: 0213,
        title: "Define the project icon URL explicitly",
        message: "Define the <PackageIconUrl> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages " +
            "and for maximum compatibility with external tools, " +
            "explicitly define the deprecated <PackageIconUrl> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefinePackageId => New(
        id: 0214,
        title: "Define the NuGet project ID explicitly",
        message: "Define the <PackageId> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <PackageId> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration,
        severity: DiagnosticSeverity.Info);

    public static DiagnosticDescriptor ProvideCompliantPackageIcon => New(
        id: 0215,
        title: "Provide a compliant NuGet package icon",
        message: "The package icon '{0}' {1}",
        description:
            "To ensure the creation of well-formed packages, use an image that is " +
            "128x128 and has a transparent background (PNG) for the best viewing results.",
        tags: ["Configuration", "NuGet", "package", "image", "PNG"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineProductName => New(
        id: 0216,
        title: "Define the project name explicitly",
        message: "Define the <ProductName> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure the creation of well-formed packages, " +
            "explicitly define the <ProductName> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefinePackageRequireLicenseAcceptance => New(
        id: 0217,
        title: "Define requiring license acceptance explicitly",
        message: "Define the <PackageRequireLicenseAcceptance> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure consumers of your packages are prompted or intentionally " +
            "not prompted to agree with the terms of your license, " +
            "explicitly define the <PackageRequireLicenseAcceptance> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "NuGet", "package", "license"],
        category: Category.Configuration);

    public static DiagnosticDescriptor SymbolPackageFormatSNupkgRequiresDebugTypePortable => New(
        id: 0218,
        title: "Symbol package format snupkg requires debug type portable",
        message: "The <SymbolPackageFormat> 'snupkg' requires <DebugType> to have the value 'portable'",
        description:
            "To ensure that symbol packages are created in the correct format, " +
            "the DebugType should be set to 'portable'.",
        tags: ["Configuration", "NuGet", "package", "symbols"],
        category: Category.Configuration);

    public static DiagnosticDescriptor PackablesShouldBeLibraries => New(
        id: 0219,
        title: "Packable projects should be libraries",
        message: "The <IsPackable> node is set to 'true' but the <OutputType> is not 'Library'",
        description: "Packing projects other than libraries is most likely a mistake.",
        tags: ["NuGet", "package"],
        category: Category.Bug);

    public static DiagnosticDescriptor SymbolPackageFormatSNupkgRequiresIncludeSymbolsToBeEnabled => New(
        id: 0220,
        title: "Symbol package format snupkg requires include symbols to be enabled",
        message: "The <IncludeSymbols> must be 'true' when package format is 'snupkg'",
        description:
            "To ensure that symbol packages are created <IncludeSymbols> should " +
            "be set to 'true'.",
        tags: ["Configuration", "NuGet", "package", "symbols"],
        category: Category.Configuration);

    public static DiagnosticDescriptor DefineRepositoryType => New(
        id: 0221,
        title: "Define the repository type explicitly",
        message: "Define the <RepositoryType> node explicitly or define the <IsPackable> node with value 'false'",
        description:
            "To ensure proper repository identification, " +
            "explicitly define the <RepositoryType> node or " +
            "disable package generation by defining the " +
            "<IsPackable> node with value 'false'.",
        tags: ["Configuration", "package", "compatibility", "semantic versioning"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor EnablePackageValidation => New(
        id: 0240,
        title: "Enable package validation",
        message: "Define the <EnablePackageValidation> node with value 'true' or define the <IsPackable> node with value 'false' or define the <DevelopmentDependency> node with value 'true'",
        description:
            "To ensure the (backwards) compatibility " +
            "of the API surface of your package, it is advised " +
            "to enable package validation by defining the " +
            "<EnablePackageValidation> node with value 'true'.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor DefinePackageValidationBaselineVersion => New(
        id: 0241,
        title: "Enable package baseline validation",
        message: "Define the <PackageValidationBaselineVersion> node with a previously released stable version",
        description:
            "To ensure the backwards compatibility " +
            "of the API surface of your package, it is advised " +
            "to enable package baseline validation by defining the " +
            "<PackageValidationBaselineVersion> node with the version " +
            "of the previous stable release.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor GeneratePackageOnBuildConditionally => New(
        id: 0242,
        title: "Generate NuGet packages conditionally",
        message: "Add a condition to <GeneratePackageOnBuild>",
        description:
            "To ensure that packages are not independently shipped in DEBUG " +
            "(or other) mode, a conditional statement should be defined.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Bug,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor GenerateSbom => New(
        id: 0243,
        title: "Generate software bill of materials",
        message: "{0} or define the <IsPackable> node with value 'false'",
        description:
           "To be compliant with USA legislation, a software bill of materials " +
           "should be included with a shipped package.",
        tags: ["compliance", "package", "legislation"],
        category: Category.CodeQuality,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor GenerateDocumentationFile => New(
        id: 0244,
        title: "Generate documentation file",
        message: "Define the <GenerateDocumentationFile> node with value 'true' or define the <DocumentationFile> node with a valid file path or define the <IsPackable> node with value 'false'",
        description:
           "In order for code documentation to be visible for package consumers " +
           "it is important that the documentation is generated.",
        tags: ["Configuration", "package"],
        category: Category.Clarity,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor DontMixVersionAndVersionPrefixOrVersionSuffix => New(
        id: 0245,
        title: "Don't mix Version and VersionPrefix/VersionSuffix",
        message: "Remove the <Version> node or remove the {0}",
        description:
            "Version node overrides VersionPrefix and VersionSuffix nodes " +
            ", therefore you should either remove the Version node " +
            "(if you want to use the VersionPrefix and VersionSuffix nodes) or " +
            "you should remove the VersionPrefix and VersionSuffix nodes " +
            "(if you want to use Version node).",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor DefineVersionPrefixIfVersionSuffixIsDefined => New(
        id: 0246,
        title: "Define VersionPrefix if VersionSuffix is defined",
        message: "Define the <VersionPrefix> node or remove the <VersionSuffix> node",
        description:
            "VersionSuffix indicates the desire to use the VersionPrefix and VersionSuffix system " +
            ", but when only defining the VersionSuffix node, the default value of VersionPrefix (1.0.0) " +
            "is used, which is most likely an error.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor EnableStrictModeForPackageBaselineValidation => New(
        id: 0247,
        title: "Enable strict mode for package baseline validation",
        message: "Define the <EnableStrictModeForBaselineValidation> node with value 'true' or remove the <PackageValidationBaselineVersion> node or remove the <EnablePackageValidation> node with value 'true'",
        description:
            "When ensuring backwards compatibility of the API surface " +
            "of your package, it is advised to do this in strict mode. " +
            "This helps preventing any unintentional API changes.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor EnableStrictModeForPackageRuntimeCompatibilityValidation => New(
        id: 0248,
        title: "Enable strict mode for package runtime compatibility validation",
        message: "Define the <EnableStrictModeForCompatibleTfms> node with value 'true' or remove the <EnableStrictModeForCompatibleTfms> node with value 'false' or remove the <EnablePackageValidation> node with value 'true'",
        description:
            "When building your package for multiple runtimes it " +
            "is advised to enable the strict mode of the runtime " +
            "compatibility validation.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor EnableStrictModeForPackageFrameworkCompatibilityValidation => New(
        id: 0249,
        title: "Enable strict mode for package framework compatibility validation",
        message: "Define the <EnableStrictModeForCompatibleFrameworksInPackage> node with value 'true' or remove the <EnablePackageValidation> node with value 'true'",
        description:
            "When building your package for multiple runtimes it " +
            "is advised to enable the strict mode of the framework " +
            "compatibility validation.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor GenerateApiCompatibilitySuppressionFile => New(
        id: 0250,
        title: "Generate API compatibility suppression file",
        message: "Define the <ApiCompatGenerateSuppressionFile> node with value 'true' or remove the <EnablePackageValidation> node with value 'true'",
        description:
            "This suppression file can be created manually, or automatically generated " +
            "by enabling the `GenerateCompatibilitySuppressionFile` property.It is advised " +
            "to enable this property in the project file to ensure that file is kept " +
            "up-to-date automatically.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor EnableApiCompatibilityAttributeChecks => New(
        id: 0251,
        title: "Enable API compatibility attribute checks",
        message: "Define the <ApiCompatEnableRuleAttributesMustMatch> node with value 'true' or remove the <EnablePackageValidation> node with value 'true'",
        description:
            "When package validation is enabled, it is advised to opt-in " +
            "to the strict attribute compatibility checks.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor EnableApiCompatibilityParameterNameChecks => New(
        id: 0252,
        title: "Enable API compatibility parameter name checks",
        message: "Define the <ApiCompatEnableRuleCannotChangeParameterName> node with value 'true' or remove the <EnablePackageValidation> node with value 'true'",
        description:
            "When package validation is enabled, it is advised to opt-in " +
            "to the strict parameter name compatibility checks.",
        tags: ["Configuration", "package", "compatibility"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor VersionShouldBeSemVerCompliant => New(
        id: 0253,
        title: "Versions should be compliant with Semantic Versioning",
        message: "Version '{0}' does not comply with Semantic Versioning",
        description:
            "Versions should comply with Semantic Versioning to help clarifying " +
            "the meaning of the (code) changes made.",
        tags: ["Configuration", "package", "compatibility", "semantic versioning"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor VersionPrefixShouldBeSemVerCompliant => New(
        id: 0254,
        title: "Version prefixes should be compliant with Semantic Versioning",
        message: "VersionPrefix '{0}' does not comply with Semantic Versioning",
        description:
            "Versions should comply with Semantic Versioning to help clarifying " +
            "the meaning of the (code) changes made.",
        tags: ["Configuration", "package", "compatibility", "semantic versioning"],
        category: Category.Reliability,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor DefineIsPublishable => New(
        id: 0400,
        title: "Define the project publishability explicitly",
        message: "Define the <IsPublishable> node explicitly",
        description:
            "To prevent confusion, explicitly define the " +
            "<IsPublishable> node.",
        tags: ["Configuration", "confusion"],
        category: Category.Clarity);

    public static DiagnosticDescriptor PublishExeOnly => New(
        id: 0401,
        title: "Only publish executables",
        message: "Only executables should be publishable",
        description:
            "Running dotnet publish on projects other than executables will not " +
            "publish anything and is considered a mistake.",
        tags: ["IsPublishable", "library"],
        category: Category.Bug);

    public static DiagnosticDescriptor TestProjectShouldNotBePackable => New(
        id: 0450,
        title: "Test projects should not be packable",
        message: "Set <IsPackable> to false",
        description:
            "Test projects should only be responsible for running tests. Hence " +
            "they should not be packable.",
        tags: ["Configuration", "Unit Testing"],
        category: Category.Bug);

    public static DiagnosticDescriptor TestProjectShouldNotBePublishable => New(
        id: 0451,
        title: "Test projects should not be publishable",
        message: "Set <IsPublishable> to false",
        description:
            "Test projects should only be responsible for running tests. Hence " +
            "they should not be publishable.",
        tags: ["Configuration", "Unit Testing"],
        category: Category.Bug);

    public static DiagnosticDescriptor TestProjectsRequireSdk => New(
        id: 0452,
        title: "Test projects require Microsoft.NET.Test.Sdk",
        message: @"Include <PackageReference Include=""Microsoft.NET.Test.Sdk"" PrivateAssets =""all"" />",
        description: "Tests in a test projects do not run properly without the Microsoft.NET.Test.Sdk being included.",
        tags: ["Unit Testing"],
        category: Category.Bug);

    public static DiagnosticDescriptor UsingMicrosoftNetTestSdkImpliesTestProject => New(
        id: 0453,
        title: "Using Microsoft.NET.Test.Sdk implies a test project",
        message: @"Set <IsTestProject> to true",
        description: "Including the Microsoft.NET.Test.Sdk is only useful for test projects.",
        tags: ["Unit Testing"],
        category: Category.Bug);

    public static DiagnosticDescriptor OnlyIncludePackagesWithExplicitLicense => New(
        id: 0500,
        title: "Only include packages with an explicitly defined license",
        message: "The {0} ({1}) {2}package{3} is shipped without an explicitly defined license",
        description:
            "To prevent legal issues, do not rely on third-party references that do not " +
            "come with an explicitly defined license.",
        tags: ["license"],
        category: Category.Legal);

    public static DiagnosticDescriptor PackageOnlyContainsDeprecatedLicenseUrl => New(
        id: 0501,
        title: "Package only contains a deprecated license URL",
        message: "The {0} ({1}) {2}package{4} only contains a deprecated '{3}' license URL",
        description:
            "To prevent legal issues, do not rely on third-party references that do not " +
            "come with a verifiable and not deprecated license URL.",
        tags: ["license"],
        category: Category.Legal);

    public static DiagnosticDescriptor PackageIncompatibleWithProjectLicense => New(
        id: 0502,
        title: "Only include packages compliant with project",
        message: "The {0} ({1}) {2}package{5} is distributed as {3}, which is incompatible with the {4} license of the project",
        description:
            "To prevent legal issues do not rely on third-party references with " +
            "a custom defined license that has not been manually reviewed.",
        tags: ["license"],
        category: Category.Legal,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor CustomPackageLicenseUnknown => New(
        id: 0503,
        title: "Package license is unknown",
        message: @"Add <ThirdPartyLicense Include=""{0}"" Hash=""{1}"" /> to accept the license",
        description:
            "To prevent legal issues do not rely on third-party references with " +
            "a custom defined license that has not been manually reviewed.",
        tags: ["license"],
        category: Category.Legal,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor CustomPackageLicenseHasChanged => New(
        id: 0504,
        title: "Package license has changed",
        message: "The license for {0} has changed as its hash is now {1}",
        description:
            "To prevent legal issues do not rely on third-party references where the " +
            "license has been changed without checking the changes.",
        tags: ["license"],
        category: Category.Legal,
        severity: DiagnosticSeverity.Warning);

    public static DiagnosticDescriptor ThirdPartyLicenseRequiresInclude => New(
        id: 0505,
        title: "Third-party license registry requires include",
        message: "Include {0}",
        description:
            "To prevent legal issues do not rely on third-party references where the " +
            "license has been changed without checking the changes.",
        tags: ["license"],
        category: Category.Legal,
        severity: DiagnosticSeverity.Error);

    public static DiagnosticDescriptor ThirdPartyLicenseRequiresHash => New(
        id: 0506,
        title: "Third-party license registry requires hash",
        message: "Hash {0}",
        description:
            "To prevent legal issues do not rely on third-party references where the " +
            "license has been changed without checking the changes.",
        tags: ["license"],
        category: Category.Legal,
        severity: DiagnosticSeverity.Error);

    public static DiagnosticDescriptor ThirdPartyLicenseIsUnconditional => New(
        id: 0507,
        title: "Third-party license registry must be unconditional",
        message: "The <ThirdPartyLicense> can not be conditional",
        description:
            "To prevent legal issues do not rely on third-party references where the " +
            "license has been changed without checking the changes.",
        tags: ["license"],
        category: Category.Legal,
        severity: DiagnosticSeverity.Error);

    public static DiagnosticDescriptor OrderThirdPartyLicensesAlphabetically => New(
        id: 0508,
        title: "Order third-party licenses alphabetically",
        message: "Third-party license '{0}' is not ordered alphabetically and should appear before '{1}'",
        description: "Not ordering third-party licenses alphabetically is considered noise.",
        tags: ["Configuration", "confusion", "license"],
        category: Category.Clarity);

    public static DiagnosticDescriptor PackageCacheCouldNotBeResolved => New(
        id: 0509,
        title: "NuGet package cache could not be resolved",
        message: "The NuGet package cache ({0}) could not be resolved",
        description:
            "The rules that check for licenses need (read) access to the package " +
            "cache. If that location could not be resolved, none of those rules " +
            "work properly.",
        tags: ["Configuration", "NuGet", "license"],
        category: Category.Configuration);

    public static DiagnosticDescriptor AvoidGeneratePackageOnBuildWhenNotPackable => New(
        id: 0600,
        title: "Avoid generating packages on build if not packable",
        message: "Avoid defining <GeneratePackageOnBuild> node explicitly when <IsPackable> is 'false'",
        description:
            "The <GeneratePackageOnBuild> option has no effect " +
            "when the <IsPackable> node is disabled. " +
            "Removing the <GeneratePackageOnBuild> " +
            "node will reduce noise.",
        tags: ["Configuration", "NuGet", "package"],
        category: Category.Configuration);

    public static DiagnosticDescriptor AvoidCompileItemInSdk => New(
        id: 0700,
        title: "Avoid defining <Compile> items in SDK project",
        message: "The .net.csproj SDK project should not contain <Compile> items",
        description:
            "The .net.csproj SDK project is a placeholder for non-compiling " +
            "files. Compile items should be avoided.",
        tags: ["SDK", "NuGet", "package"],
        category: Category.SDK);

    public static DiagnosticDescriptor ConfigureCentralPackageVersionManagement => New(
        id: 0800,
        title: "Configure Central Package Management explicitly",
        message: "Define the <ManagePackageVersionsCentrally> node with the value 'true', or 'false'",
        description:
            "In situations where you manage common dependencies for many " +
            "different projects, you can leverage Central Package Version " +
            "Management (CPM) features to do all of this from a single location.",
        tags: ["configuration", "versioning"],
        category: Category.CPM);

    public static DiagnosticDescriptor IncludeDirectoryPackagesProps => New(
        id: 0801,
        title: "Include 'Directory.Packages.props'",
        message: "The file 'Directory.Packages.props' could not be located",
        description: "When CPM is enabled 'Directory.Packages.props' should be resolvable.",
        tags: ["configuration", "versioning"],
        category: Category.CPM);

    public static DiagnosticDescriptor EnableCentralPackageManagementCentrally => New(
        id: 0802,
        title: "Enable Central Package Management centrally",
        message: "Enable <ManagePackageVersionsCentrally> in 'Directory.Packages.props' or a shared props file",
        description: "Enabling it per project would defy the purpose of CPM.",
        tags: ["Maintainability"],
        category: Category.CPM);

    public static DiagnosticDescriptor UseVersionOverrideOnlyWithCpm => New(
        id: 0803,
        title: "Use VersionOverride only with Central Package Management enabled",
        message: "Use Version instead of VersionOverride when CPM is not enabled",
        description:
            "When CPM is not enabled the use of <PackageReference VersionOverride /> " +
            "`has no effect, and is most likely a mistake.",
        tags: ["Maintainability"],
        category: Category.CPM);

    public static DiagnosticDescriptor UseVersionOnlyWithoutCpm => New(
        id: 0804,
        title: "Use Version only with Central Package Management not enabled",
        message: "Do not use Version when CPM is enabled",
        description:
            "When CPM is enabled the use of <PackageReference Version /> " +
            "`has no effect, and is most likely a mistake.",
        tags: ["Maintainability"],
        category: Category.CPM);

    public static DiagnosticDescriptor DefinePackageReferenceVersion => New(
        id: 0805,
        title: "Define version for PackageReference",
        message: "Define version for '{0}' PackageReference",
        description:
            "PackageReference nodes require a version number in order to " +
            "properly resolve the package. This can be done by either using the " +
            "Version attribute on the PackageReference node, or by using a matching " +
            "PackageVersion node.",
        tags: ["NuGet"],
        category: Category.CPM);

    public static DiagnosticDescriptor VersionOverrideShouldChangeVersion => New(
        id: 0806,
        title: "VersionOverride should change the version",
        message: "Remove VersionOverride or change it to a version different than defined by the CPM",
        description:
            "The use of VersionOverride on a <PackageReference> is only useful " +
            "when it defines a different version than already defined by the CPM.",
        tags: ["Bug"],
        category: Category.CPM);

    public static DiagnosticDescriptor OnlyUseDirectoryPackagesPropsForCPM => New(
        id: 0807,
        title: "Only use Directory.Packages.props for Central Package Management",
        message: "As <{0}> is not about Central Package Management it should not be in Directory.Packages.props",
        description:
            "The use of VersionOverride on a <PackageReference> is only useful " +
            "when it defines a different version than already defined by the CPM.",
        tags: ["Bug"],
        category: Category.CPM);

    public static DiagnosticDescriptor DefineCpmRelatedConfigInDirectoryPackages => New(
        id: 0808,
        title: "Define CPM related configuration only in Directory.Packages.props",
        message: "The <{0}> should be defined in the Directory.Packages.props",
        description:
            "The use of <GlobalPackageReference> is only useful " +
            "when defined in Directory.Packages.props.",
        tags: ["CPM"],
        category: Category.CPM);

    public static DiagnosticDescriptor GlobalPackageReferencesAreMeantForPrivateAssetsOnly => New(
        id: 0809,
        title: "Global package references are meant for private assets only",
        message: "The global package reference '{0}' is not supposed to be a private asset",
        description:
            "When using <GlobalPackageReference>, the reference is included as " +
            "private asset. Packages not meant as private asset should not be " +
            "included via a global package reference.",
        tags: ["Bug", "private", "assets"],
        category: Category.CPM);

    public static DiagnosticDescriptor RemoveUnusedPackageVersions => New(
        id: 0810,
        title: "Remove unused package versions",
        message: "Remove unused <PackageVersion> '{0}'",
        description:
            "Keeping a package version for a package that is not used is " +
            "adding noise to the Directory.Packages.props file.",
        tags: ["noise", "SDK"],
        category: Category.CPM);

    public static DiagnosticDescriptor AlignDirectoryBuildAndPackages => New(
        id: 0811,
        title: "Directory.Build.props and Directory.Packages.props should be in the same directory",
        message: "The imported {0} and {1} are not in the same directory",
        description:
            "To prevent confusion, the Directory.Build.props and Directory.Packages.props " +
            "imported by a MS build project file, should be in the same directory.",
        tags: ["build", "import", "CPM"],
        category: Category.Clarity);

    public static DiagnosticDescriptor RemoveRedundantReferencesForGloballyReferenced => New(
        id: 0812,
        title: "Remove redundant packages references that are globally referenced",
        message: "Remove redundant reference '{0}'",
        description:
            "Importing packages twice is only adding noise.",
        tags: ["package", "import", "duplicate"],
        category: Category.Clarity);

    public static DiagnosticDescriptor GlobalPackageReferencesOnlyWorkWithCpm => New(
    id: 0813,
    title: "Global package references only work when CPM is enabled",
    message: "Global package reference '{0}' is ignored as CPM is disabled",
    description:
        "To benefit from <GlobalPackageReference>'s, CPM has to be enabled.",
    tags: ["package", "import"],
    category: Category.Bug);

    public static DiagnosticDescriptor UseAnalyzersForPackages => New(
        id: 1001,
        title: "Use analyzers for packages",
        message: "Use {0} to analyze {1}",
        description:
            "Some NuGet packages come with their own/dedicated Roslyn analyzers; " +
            "they just contain rules to improve the usage of those packages. " +
            "In order to get the best out of those NuGet packages, their " +
            "analyzer(s) should be used.",
        tags: ["roslyn", "analyzer", "NuGet"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor UseDotNetAnalyzers => New(
        id: 1002,
        title: "Use Microsoft's .NET analyzers",
        message: "Use Microsoft's .NET analyzers by setting <EnableNETAnalyzers> to true",
        description: "Improve the code quality by adding Microsoft's Roslyn analyzers.",
        tags: ["roslyn", "analyzer", "Microsoft"],
        category: Category.CodeQuality,
        isEnabled: false);

    public static DiagnosticDescriptor UseSonarAnalyzers => New(
        id: 1003,
        title: "Use Sonar analyzers for packages",
        message: "Add {0}",
        description: "Improve the code quality by adding Sonar's Roslyn analyzers.",
        tags: ["roslyn", "analyzer", "Sonar"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor SuppressNuGetIssuesPerPackage => New(
        id: 1005,
        title: "Suppress NuGet issues per package",
        message: "Solve issue {0} or suppress it on the reported package",
        description:
            "As the raised issues are reported on a specific dependency, it " +
            "is best to suppress it on that specific dependency only " +
            "(assuming it is safe to do so).",
        tags: ["NuGet", "suppression"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor SuppressNuGetAdvisoriesPerVulnerability => New(
        id: 1006,
        title: "Suppress NuGet advisories per vulnerability",
        message: "Solve issue {0} or suppress it using <NuGetAuditSuppress>",
        description:
            "As the raised advisories are reported on a specific vulnerability, it " +
            "is best to suppress it on that specific vulnerability only (assuming " +
            "it is safe to do so) using <NuGetAuditSuppress>.",
        tags: ["NuGet", "suppression"],
        category: Category.Security);

    public static DiagnosticDescriptor RemoveConfigurationNotConfigurableRule => New(
        id: 1008,
        title: "Remove configuration for not-configurable rule",
        message: "Rule {0} is not-configurable and cannot be modified",
        description:
            "Configuring severity or suppression of non-configurable rules " +
            "are redundant and should be removed.",
        tags: ["suppression", "severity", "warning", "error"],
        category: Category.Configuration);

    public static DiagnosticDescriptor RemoveDroppedRuleConfiguration => New(
        id: 1009,
        title: "Remove configuration for dropped rule",
        message: "Rule {0} does no longer exist",
        description:
            "Configuring severity or suppression of dropped rules " +
            "are redundant and should be removed.",
        tags: ["suppression", "severity", "warning", "error"],
        category: Category.Configuration);

    public static DiagnosticDescriptor AvoidEnablingDeprecatedRules => New(
        id: 1010,
        title: "Avoid enabling deprecated rules",
        message: "Rule {0} is deprecated and should not be enabled",
        description:
            "Enabling deprecated rules has no effect, as they are no longer " +
            "evaluated by the compiler.",
        tags: [".globalconfig", "diagnostic", "deprecated"],
        category: Category.Configuration);

    public static DiagnosticDescriptor AvoidUsingMoq => New(
        id: 1100,
        title: "Avoid using Moq",
        message: "Do not use Moq",
        description: "Moq has built in data harvesting that violates GDPR.",
        tags: ["GDPR", "privacy"],
        category: Category.Security,
        isEnabled: false);

    public static DiagnosticDescriptor PackageReferencesShouldBeStable => New(
        id: 1101,
        title: "Package references should have stable versions",
        message: "Use a stable version of '{0}', instead of '{1}'",
        description: "The use of nightly builds and other pre-releases should be avoided.",
        tags: ["NuGet", "Versioning"],
        category: Category.Reliability);

    public static DiagnosticDescriptor UseCoverletCollectorOrMsBuild => New(
        id: 1102,
        title: "Use Coverlet Collector or MSBuild",
        message: "Choose either coverlet.collector or coverlet.msbuild",
        description:
            "The packages coverlet.collector and coverlet.msbuild have the " +
            "same purpose but should not be used together.",
        tags: ["coverlet", "code", "coverage"],
        category: Category.Bug);

    public static DiagnosticDescriptor TUnitTestProjectMustBeExe => New(
        id: 1103,
        title: "TUnit test projects must be executable",
        message: "Set <OutputType> to exe to run the TUnit tests",
        description:
            "TUnit builds upon the Microsoft.Testing.Platform which requires " +
            "the project to be an executable.",
        tags: ["TUnit", "unit", "test"],
        category: Category.Bug);

    public static DiagnosticDescriptor TUnitTestProjectShouldNotIncludeSdk => New(
        id: 1104,
        title: "TUnit conflicts with Microsoft.NET.Test.Sdk",
        message: "Remove either TUnit or Microsoft.NET.Test.Sdk as they can not be combined",
        description:
            "The use of the Microsoft.NET.Test.Sdk interferes with the working " +
            "of TUnit, therefore they can not be combined.",
        tags: ["TUnit", "unit", "test"],
        category: Category.Bug);

    public static DiagnosticDescriptor ExcludePrivateAssetDependencies => New(
        id: 1200,
        title: "Exclude private assets as project file dependency",
        message: "Mark the package reference \"{0}\" as a private asset",
        description:
            "Private assets (such as analyzers) will not result in being a " +
            "project dependency after being compiled.",
        tags: ["private", "asset", "dependencies", "dependency"],
        category: Category.CodeQuality);

    public static DiagnosticDescriptor AvoidExecutableDependencies => New(
        id: 1300,
        title: "Avoid project references to executables",
        message: "Remove the project reference to executable {0}",
        description: "Executables should not be referenced by other projects",
        tags: ["project", "reference", "design"],
        category: Category.Design);

    public static DiagnosticDescriptor DependentProjectsShouldBePackable => New(
        id: 1301,
        title: "Project references to packable targets should be packable",
        message: "Project reference {0} is not packable",
        description: "Packable projects should only reference packable projects",
        tags: ["project", "reference", "design"],
        category: Category.Design);

    public static DiagnosticDescriptor AvoidTestProjectDependencies => New(
        id: 1302,
        title: "Avoid project references to test projects",
        message: "Remove the project reference to test project {0}",
        description: "Test projects should not be referenced by other projects",
        tags: ["project", "reference", "design"],
        category: Category.Design);

    public static DiagnosticDescriptor AvoidBenchmarkProjectDependencies => New(
        id: 1303,
        title: "Avoid project references to benchmark projects",
        message: "Remove the project reference to benchmark project {0}",
        description: "Benchmark projects should not be referenced by other projects",
        tags: ["project", "reference", "design"],
        category: Category.Design);

    public static DiagnosticDescriptor IndentXml => New(
        id: 1700,
        title: "Indent XML files",
        message: "The element <{0}> has not been properly indented",
        description: "To improve readability, XML elements should be properly indented.",
        tags: ["XML", "indentation"],
        category: Category.Formatting);

    public static DiagnosticDescriptor UseCDATAForLargeTexts => New(
        id: 1701,
        title: "Use <![CDATA[ for large texts",
        message: "Add <![CDATA[ and ]]> around this text",
        description: "To improve readability, large texts should be CDATA.",
        tags: ["XML", "CDATA"],
        category: Category.Formatting);

    public static DiagnosticDescriptor OmitXmlDeclarations => New(
        id: 1702,
        title: "Omit XML declarations",
        message: "Remove the XML declaration as it is redundant",
        description: "The XML declaration is redundant for MS Build project files.",
        tags: ["XML", "declaration"],
        category: Category.Formatting);

    public static DiagnosticDescriptor ChildElementsShouldBeSeparated => New(
        id: 1703,
        title: "MSBuild child elements should be separated by an empty line",
        message: "{0} empty line",
        description:
            "To improve readability, MSBuild child elements should be " +
            "separated by empty lines.",
        tags: ["XML", "MSBuild"],
        category: Category.Formatting);

    public static DiagnosticDescriptor OnlyUseUTF8WithoutBom => New(
        id: 3000,
        title: "Only use UTF-8 encoding without BOM",
        message: "This file is using UTF-8 encoding with BOM",
        description:
            "The use of BOM for UTF-8 can cause systems to malfunction. This " +
            "includes multiple web based files such as Javascript and CSS.",
        tags: ["encoding", "UTF-8"],
        category: Category.Reliability);

    public static DiagnosticDescriptor TrackToDoTags => New(
        id: 3001,
        title: @"Track uses of ""TODO"" tags",
        message: @"Complete the task associated to this ""{0}"" comment",
        description:
            "Developers often use TODO tags to mark areas in the code where " +
            "additional work or improvements are needed but are not implemented " +
            "immediately.",
        tags: ["Code smell"],
        category: Category.CodeSmell);

    public static DiagnosticDescriptor RemoveCommentedOutCode => New(
        id: 3002,
        title: "Remove commented-out code",
        message: "Remove the commented-out code",
        description:
            "Commented-out code adds noise to a file and makes it harder to " +
            "follow the code that should be executed.",
        tags: ["XML", "comment", "code"],
        category: Category.Noise);

    public static DiagnosticDescriptor TrimWhitespace => New(
        id: 3003,
        title: "Trim whitespace",
        message: "Remove {0} whitespace",
        description:
            "Leading or trailing insignificant whitespace can cause syntax " +
            "errors or make the comparing of file changes harder.",
        tags: ["XML", "leading", "trailing", "whitespace", "trim"],
        category: Category.Noise);

#pragma warning disable S107 // Methods should not have too many parameters
    // it calls a ctor with even more arguments.
    public static DiagnosticDescriptor New(
        int id,
        string title,
        string message,
        string description,
        string[] tags,
        Category category,
        DiagnosticSeverity? severity = null,
        bool isEnabled = true)
#pragma warning restore S107 // Methods should not have too many parameters
    {
        var defaultSeverity = category switch
        {
            _ when severity is { } severity_ => severity_,
            Category.SyntaxError => DiagnosticSeverity.Error,
            _ => DiagnosticSeverity.Warning,
        };

        return new(
            id: $"Proj{id:0000}",
            title: title,
            messageFormat: message,
            customTags: tags,
            category: category.ToString(),
            defaultSeverity: defaultSeverity,
            isEnabledByDefault: isEnabled,
            description: description,
            helpLinkUri: $"https://dotnet-project-file-analyzers.github.io/rules/Proj{id:0000}.html");
    }
}
