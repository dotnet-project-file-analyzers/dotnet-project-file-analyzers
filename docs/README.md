![.NET Project File Analyzers logo](design/logo_128x128.png)
# .NET Project File Analyzers
is a [NuGet](https://www.nuget.org/packages/DotNetProjectFile.Analyzers/) package
containing [Roslyn](https://docs.microsoft.com/dotnet/csharp/roslyn-sdk/)
(static code) [analyzers](https://docs.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.diagnosticanalyzer)
that report issues on .NET project files.

The documentation reflects the current repository state of the features, not the
released ones. Check the [Release Notes](https://www.nuget.org/packages/DotNetProjectFile.Analyzers#releasenotes-body-tab)
to understand if the documented feature you want to use has been released.

## Purpose
We consider all files in a project - so not only those that are compiled - part
of the codebase. We strongly believe that all files should be easy to read,
maintain, or to adjust. Our analyzers help with that. They spot noise, bugs,
inconsistencies, incorrect formatting, and misusage.

All rules come with a clear explanation on why the spotted issue is a bad
practice, and how the code should be adjusted. We hope that as a result,
developers using our analyzers also learn a thing while working with them.

## Installation
[![DotNetProjectFile.Analyzers](https://img.shields.io/nuget/v/DotNetProjectFile.Analyzers)![DotNetProjectFile.Analyzers](https://img.shields.io/nuget/dt/DotNetProjectFile.Analyzers)](https://www.nuget.org/packages/DotNetProjectFile.Analyzers)

To use the analyzers, you must include the analyzer package in your project file:
``` xml
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <PackageReference Include="DotNetProjectFile.Analyzers" Version="*" PrivateAssets="all" />
  </ItemGroup>

</Project>
```
Or via the command line:
``` bash
dotnet package add DotNetProjectFile.Analyzers
```

## Configuration
How to configure (the severity of) rules is described [here](general/configuration.md).

## Sdk
.NET Project File Analyzers ships with its own SDK. This allows files shared by
multiple projects to be analyzed. More info can be found [here](general/sdk.md).

## GitHub repository
The source code can be found at GitHub: [github.com/dotnet-project-file-analyzers](https://github.com/dotnet-project-file-analyzers/dotnet-project-file-analyzers).

## Issues and suggestions
Issues (false positives, false negatives, etc.), and (rule) suggestions can be
reported to the [GitHub repository](https://github.com/dotnet-project-file-analyzers/dotnet-project-file-analyzers/issues).

## MS Build project file rules
* [**Proj0001** MS Build project file could not be located](rules/Proj0001.md)
* [**Proj0002** Upgrade legacy MS Build project files](rules/Proj0002.md)
* [**Proj0003** Define usings explicitly](rules/Proj0003.md)
* [**Proj0004** Run NuGet security audits automatically](rules/Proj0004.md)
* [**Proj0005** Define package reference assets as attributes](rules/Proj0005.md)
* [**Proj0006** Add additional files to improve static code analysis](rules/Proj0006.md)
* [**Proj0007** Remove empty nodes](rules/Proj0007.md)
* [**Proj0008** Remove folder nodes](rules/Proj0008.md)
* [**Proj0009** Use the TargetFramework node for a single target framework](rules/Proj0009.md)
* [**Proj0010** Define OutputType explicitly](rules/Proj0010.md)
* [**Proj0011** Define properties once](rules/Proj0011.md)
* [**Proj0012** Reassign properties with different value](rules/Proj0012.md)
* [**Proj0013** Include package references only once](rules/Proj0013.md)
* [**Proj0014** Include project references only once](rules/Proj0014.md)
* [**Proj0015** Order package references alphabetically](rules/Proj0015.md)
* [**Proj0016** Order project references alphabetically](rules/Proj0016.md)
* [**Proj0017** Can't create alias for static using directive](rules/Proj0017.md)
* [**Proj0018** Order using directives by type](rules/Proj0018.md)
* [**Proj0019** Order using directives alphabetically](rules/Proj0019.md)
* [**Proj0020** Item group should only contain nodes of a single type](rules/Proj0020.md)
* [**Proj0021** Build actions should have a single task](rules/Proj0021.md)
* [**Proj0022** Build action includes should exist](rules/Proj0022.md)
* [**Proj0023** Use forward slashes in paths](rules/Proj0023.md)
* [**Proj0024** Order package versions alphabetically](rules/Proj0024.md)
* [**Proj0025** Migrate from ruleset file to .globalconfig file](rules/Proj0025.md)
* [**Proj0026** Remove IncludeAssets when redundant](rules/Proj0026.md)
* [**Proj0027** Override &lt;TargetFrameworks&gt; with &lt;TargetFramework&gt;](rules/Proj0027.md)
* [**Proj0028** Define conditions on level 1](rules/Proj0028.md)
* [**Proj0029** Use C# specific properties only when applicable](rules/Proj0029.md)
* [**Proj0030** Use VB.NET specific properties only when applicable](rules/Proj0030.md)
* [**Proj0031** Adopt preferred casing of nodes](rules/Proj0031.md)
* [**Proj0032** Migrate away from BinaryFormatter](rules/Proj0032.md)
* [**Proj0033** Project reference includes should exist](rules/Proj0033.md)
* [**Proj0034** Import statement could not be resolved by the analyzer](rules/Proj0034.md)
* [**Proj0035** Remove deprecated RestoreProjectStyle property](rules/Proj0035.md)
* [**Proj0036** Remove None when redundant](rules/Proj0036.md)
* [**Proj0037** Exclude runtime when all assets are private](rules/Proj0037.md)
* [**Proj0038** Fully specify NoWarn rule IDs](rules/Proj0038.md)
* [**Proj0039** Treat all warnings as errors is considered a bad practice](rules/Proj0039.md)
* [**Proj0040** Run NuGet security audits on transitive dependencies too](rules/Proj0040.md)
* [**Proj0041** NuGet security audits should report on moderate issues at minimum](rules/Proj0041.md)
* [**Proj0042** Enable &lt;ContinuousIntegrationBuild&gt; when running in CI pipeline](rules/Proj0042.md)
* [**Proj0043** Use lock files](rules/Proj0043.md)
* [**Proj0044** Enable &lt;RestoreLockedMode&gt; when &lt;ContinuousIntegrationBuild&gt; is enabled](rules/Proj0044.md)
* [**Proj0045** Convention-based MSBuild file names should use correct casing](rules/Proj0045.md)
* [**Proj0046** Update statements should change state](rules/Proj0046.md)
* [**Proj0047** Label item groups that disable compilation items](rules/Proj0047.md)
* [**Proj0048** Language version should be set to an explicit version number](rules/Proj0048.md)
* [**Proj0049** Prefer the latest released language version](rules/Proj0049.md)
* [**Proj0050** Enforce code-style in builds](rules/Proj0050.md)
* [**Proj0051** Project reference must be case-consistent with the file system](rules/Proj0051.md)
* [**Proj0052** Prefer attributes over element](rules/Proj0052.md)
* [**Proj0053** Run analyzers during build](rules/Proj0053.md)
* [**Proj0054** Avoid changing compiler tools](rules/Proj0054.md)
* [**Proj0055** Enable nullability analysis for C#](rules/Proj0055.md)
* [**Proj0056** Enable nullability analysis for F#](rules/Proj0056.md)
* [**Proj0057** Keep paths portable](rules/Proj0057.md)
* [**Proj0058** Remove legacy project nodes](rules/Proj0058.md)

### Packaging
* [**Proj0200** Define IsPackable explicitly](rules/Proj0200.md)
* [**Proj0201** Define the project version explicitly](rules/Proj0201.md)
* [**Proj0202** Define the project description explicitly](rules/Proj0202.md)
* [**Proj0203** Define the project authors explicitly](rules/Proj0203.md)
* [**Proj0204** Define the project tags explicitly](rules/Proj0204.md)
* [**Proj0205** Define the project repository URL explicitly](rules/Proj0205.md)
* [**Proj0206** Define the project URL explicitly](rules/Proj0206.md)
* [**Proj0207** Define the project copyright explicitly](rules/Proj0207.md)
* [**Proj0208** Define the project release notes explicitly](rules/Proj0208.md)
* [**Proj0209** Define the project readme file explicitly](rules/Proj0209.md)
* [**Proj0210** Define the project license explicitly](rules/Proj0210.md)
* [**Proj0211** Avoid using deprecated license definition](rules/Proj0211.md)
* [**Proj0212** Define the project icon file explicitly](rules/Proj0212.md)
* [**Proj0213** Define the project icon URL explicitly](rules/Proj0213.md)
* [**Proj0214** Define the NuGet project ID explicitly](rules/Proj0214.md)
* [**Proj0215** Provide a compliant NuGet package icon](rules/Proj0215.md)
* [**Proj0216** Define the product name explicitly](rules/Proj0216.md)
* [**Proj0217** Define requiring license acceptance explicitly](rules/Proj0217.md)
* [**Proj0218** Symbol package format snupkg requires debug type portable](rules/Proj0218.md)
* [**Proj0219** Packable projects should be libraries](rules/Proj0219.md)
* [**Proj0220** Symbol package format snupkg requires include symbols to be enabled](rules/Proj0220.md)
* [**Proj0221** Define the repository type explicitly](rules/Proj0221.md)
* [**Proj0240** Enable package validation](rules/Proj0240.md)
* [**Proj0241** Enable package baseline validation](rules/Proj0241.md)
* [**Proj0242** Generate NuGet packages conditionally](rules/Proj0242.md)
* [**Proj0243** Generate software bill of materials](rules/Proj0243.md)
* [**Proj0244** Generate documentation file](rules/Proj0244.md)
* [**Proj0245** Don't mix Version and VersionPrefix/VersionSuffix](rules/Proj0245.md)
* [**Proj0246** Define VersionPrefix if VersionSuffix is defined](rules/Proj0246.md)
* [**Proj0247** Enable strict mode for package baseline validation](rules/Proj0247.md)
* [**Proj0248** Enable strict mode for package runtime compatibility validation](rules/Proj0248.md)
* [**Proj0249** Enable strict mode for package framework compatibility validation](rules/Proj0249.md)
* [**Proj0250** Generate API compatibility suppression file](rules/Proj0250.md)
* [**Proj0251** Enable API compatibility attribute checks](rules/Proj0251.md)
* [**Proj0252** Enable API compatibility parameter name checks](rules/Proj0252.md)
* [**Proj0253** Versions should be compliant with Semantic Versioning](rules/Proj0253.md)
* [**Proj0254** Version prefixes should be compliant with Semantic Versioning](rules/Proj0254.md)
* [**Proj0600** Avoid generating packages on build if not packable](rules/Proj0600.md)

### Publishing
* [**Proj0400** Define the project publishability explicitly](rules/Proj0400.md)
* [**Proj0401** Only publish executables](rules/Proj0401.md)

### Test projects
* [**Proj0450** Test projects should not be packable](rules/Proj0450.md)
* [**Proj0451** Test projects should not be publishable](rules/Proj0451.md)
* [**Proj0452** Test projects require Microsoft.NET.Test.Sdk](rules/Proj0452.md)
* [**Proj0453** Using Microsoft.NET.Test.Sdk implies a test project](rules/Proj0453.md)

### Licensing
* [**Proj0500** Only include packages with an explicitly defined license](rules/Proj0500.md)
* [**Proj0501** Package only contains a deprecated license URL](rules/Proj0501.md)
* [**Proj0502** Only include packages compliant with project license](rules/Proj0502.md)
* [**Proj0503** Package license is unknown](rules/Proj0503.md)
* [**Proj0504** Package license has changed](rules/Proj0504.md)
* [**Proj0505** Third-party license registry requires include](rules/Proj0505.md)
* [**Proj0506** Third-party license registry requires hash](rules/Proj0506.md)
* [**Proj0507** Third-party license registry must be unconditional](rules/Proj0507.md)
* [**Proj0508** Order third-party licenses alphabetically](rules/Proj0508.md)
* [**Proj0509** NuGet package cache could not be resolved](rules/Proj0509.md)

### .NET Project File Analyzers SDK
* [**Proj0700** Avoid defining &lt;Compile&gt; items in SDK project](rules/Proj0700.md)

### Central Package Management
* [**Proj0800** Configure Central Package Management](rules/Proj0800.md)
* [**Proj0801** Include 'Directory.Packages.props'](rules/Proj0801.md)
* [**Proj0802** Enable Central Package Management centrally](rules/Proj0802.md)
* [**Proj0803** Use VersionOverride only with Central Package Management enabled](rules/Proj0803.md)
* [**Proj0804** Use Version only with Central Package Management not enabled](rules/Proj0804.md)
* [**Proj0805** Define version for PackageReference](rules/Proj0805.md)
* [**Proj0806** VersionOverride should change the version](rules/Proj0806.md)
* [**Proj0807** Use Directory.Packages.props only for Central Package Management](rules/Proj0807.md)
* [**Proj0808** Define CPM related configuration only in Directory.Packages.props](rules/Proj0808.md)
* [**Proj0809** Global package references are meant for private assets only](rules/Proj0809.md)
* [**Proj0810** Remove unused package versions](rules/Proj0810.md)
* [**Proj0811** Directory.Build.props and Directory.Packages.props should be in the same directory](rules/Proj0811.md)
* [**Proj0812** Remove redundant packages references that are globally referenced](rules/Proj0812.md)
* [**Proj0813** Global package references only work when CPM is enabled](rules/Proj0813.md)
 
### Analyzers
* [**Proj1001** Use analyzers for packages](rules/Proj1001.md)
* [**Proj1002** Use Microsoft's analyzers](rules/Proj1002.md)
* [**Proj1003** Use Sonar analyzers](rules/Proj1003.md)
* [**Proj1004** .NET Project File Analyzers SDK no longer requires separate package](rules/Proj1004.md)
* [**Proj1005** Suppress NuGet issues per package](rules/Proj1005.md)
* [**Proj1006** Suppress NuGet advisories per vulnerability](rules/Proj1006.md)
* [**Proj1007** Non-Roslyn languages require .NET Project File Analyzers SDK](rules/Proj1007.md)
* [**Proj1008** Remove configuration for not-configurable rule](rules/Proj1008.md)
* [**Proj1009** Remove configuration for dropped rule](rules/Proj1009.md)
* [**Proj1010** Avoid enabling deprecated rules](rules/Proj1010.md)

### Design
* [**Proj1300** Avoid project references to executables](rules/Proj1300.md)
* [**Proj1301** Project references of packable targets should be packable](rules/Proj1301.md)
* [**Proj1302** Avoid project references to test projects](rules/Proj1302.md)
* [**Proj1303** Avoid project references to benchmark projects](rules/Proj1303.md)

### Formatting
* [**Proj1700** Indent XML](rules/Proj1700.md)
* [**Proj1701** Use CDATA for large texts](rules/Proj1701.md)
* [**Proj1702** Omit XML declarations](rules/Proj1702.md)
* [**Proj1703** MSBuild child elements should be separated by an empty line](rules/Proj1703.md)

### Other
* [**Proj1100** Avoid using Moq](rules/Proj1100.md)
* [**Proj1101** Package references should have stable versions](rules/Proj1101.md)
* [**Proj1102** Use Coverlet Collector or MSBuild](rules/Proj1102.md)
* [**Proj1103** TUnit test projects must be executable](rules/Proj1103.md)
* [**Proj1104** TUnit conflicts with Microsoft.NET.Test.Sdk](rules/Proj1104.md)
* [**Proj1200** Exclude private assets as project file dependency](rules/Proj1200.md)

## Resource file rules
* [**Proj2000** Embed valid resource files](rules/Proj2000.md)
* [**Proj2001** Define data in a resource file](rules/Proj2001.md)
* [**Proj2002** Sort resource file values alphabetically](rules/Proj2002.md)
* [**Proj2003** Add invariant fallback resources](rules/Proj2003.md)
* [**Proj2004** Add invariant fallback values](rules/Proj2004.md)
* [**Proj2005** Escape XML nodes of resource values](rules/Proj2005.md)
* [**Proj2100** Indent RESX](rules/Proj2100.md)

## Generic
* [**Proj3000** Only use UTF-8 without BOM](rules/Proj3000.md)
* [**Proj3001** Track uses of "TODO" tags](rules/Proj3001.md)
* [**Proj3002** Remove commented-out code](rules/Proj3002.md)
* [**Proj3003** Trim whitespace](rules/Proj3003.md)

## NuGet configuration
* [**Proj0300** Configure NuGet explicitly](rules/Proj0300.md)
* [**Proj0301** Clear previously defined package sources](rules/Proj0301.md)
* [**Proj0302** NuGet authentication should be secure](rules/Proj0302.md)
* [**Proj0303** Define a mapping for each package source](rules/Proj0303.md)
* [**Proj0304** Package source mappings should be unique](rules/Proj0304.md)
* [**Proj0305** Last source map should map all packages](rules/Proj0305.md)
* [**Proj0306** Avoid local package sources](rules/Proj0306.md)

## INI
* [**Proj4000** Invalid INI file](rules/Proj4000.md)
* [**Proj4001** Invalid INI header](rules/Proj4001.md)
* [**Proj4002** Invalid INI key-value pair](rules/Proj4002.md)
* [**Proj4010** Sections should contain at least one key-value pair](rules/Proj4010.md)
* [**Proj4011** Define INI key once](rules/Proj4011.md)
* [**Proj4012** Comma separated values should not end with a comma](rules/Proj4012.md)
* [**Proj4013** Comma separated values should not have a space after the comma](rules/Proj4013.md)

## .globalconfig
* [**Proj4025** Remove section header](rules/Proj4025.md)
* [**Proj4026** Specify is_global](rules/Proj4026.md)
* [**Proj4027** Use valid diagnostic severity value](rules/Proj4027.md)
* [**Proj4028** Use explicit diagnostic severity level](rules/Proj4028.md)
* [**Proj4029** Use known diagnostic IDs](rules/Proj4029.md)
* [**Proj4030** Avoid global diagnostic suppression](rules/Proj4030.md)
* [**Proj4031** Avoid global diagnostic severity configuration](rules/Proj4031.md)

## .editorconfig
* [**Proj4050** Header must be a GLOB](rules/Proj4050.md)
* [**Proj4051** Use equals sign for key-value assignments](rules/Proj4051.md)
* [**Proj4052** Use global configuration for Roslyn diagnostics](rules/Proj4052.md)
 
## SLNX
* [**Proj5000** Use SLNX solution files](rules/Proj5000.md)
* [**Proj5001** Remove SLN solution files](rules/Proj5001.md)
* [**Proj5005** Omit Project ID's](rules/Proj5005.md)
* [**Proj5006** Included files should exist](rules/Proj5006.md)

## JSON
* [**Proj6000** Invalid JSON file](rules/Proj6000.md)
* [**Proj6010** global.json should exist](rules/Proj6010.md)
* [**Proj6011** Specify SDK version](rules/Proj6011.md)
* [**Proj6012** Specify SDK version roll-forward policy](rules/Proj6012.md)
* [**Proj6013** Disable SDK version roll-forward when using lock files](rules/Proj6013.md)
* [**Proj6014** Specify stable SDK version](rules/Proj6014.md)

## SonarQube integration
By default, results by .NET project file analyzers are included in SonarQube
reports. Read [here](general/sonar-integration.md) more about how this works.

## License
.NET Project File Analyzers is licensed under [MIT](../LICENSE.MD).
