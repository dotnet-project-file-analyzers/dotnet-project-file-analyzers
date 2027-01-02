namespace Rules.MS_Build.Generate_SBOM;

public class Reports
{
    [Test]
    public void on_missing_property() => new GenerateSbom()
        .ForProject("PackageWithoutSBOM.cs")
        .HasIssue(Issue.WRN("Proj0243", "Enable SBOM generation with <GenerateSBOM> is 'true' or define the <IsPackable> node with value 'false'")
        .WithSpan(00, 00, 00, 32));


    [Test]
    public void on_disabled_property() => new GenerateSbom()
        .ForProject("PackageWithSBOMDisabled.cs")
        .HasIssue(Issue.WRN("Proj0243", "Enable SBOM generation with <GenerateSBOM> is 'true' or define the <IsPackable> node with value 'false'")
        .WithSpan(05, 04, 05, 38));

    [Test]
    public void on_missing_reference() => new GenerateSbom()
        .ForProject("PackageWithoutSBOMReference.cs")
        .HasIssue(Issue.WRN("Proj0243", "Register the NuGet package 'Microsoft.Sbom.Targets' or define the <IsPackable> node with value 'false'")
        .WithSpan(05, 04, 05, 37));

    [Test]
    public void on_pack_as_tool() => new GenerateSbom()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <IsPackable>false</IsPackable>
            <PackAsTool>true</PackAsTool>
          </PropertyGroup>

        </Project>
        """)
        .HasIssue(Issue.WRN("Proj0243", "Enable SBOM generation with <GenerateSBOM> is 'true' or define the <IsPackable> node with value 'false'")
        .WithSpan(00, 00, 00, 32));
}

public class Guards
{
    [Test]
    public void not_packable() => new GenerateSbom()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <IsPackable>false</IsPackable>
          </PropertyGroup>

        </Project>
        """)
        .HasNoIssues();

    [Test]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project) => new GenerateSbom()
        .ForProject(project)
        .HasNoIssues();

    [Test]
    public void global_package_reference() => new GenerateSbom().ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <GenerateSBOM>true</GenerateSBOM>
          </PropertyGroup>

          <ItemGroup>
            <GlobalPackageReference Include="Microsoft.Sbom.Targets" Version="4.1.5" />
          </ItemGroup>

        </Project>
        """)
        .HasNoIssues();

    [Test]
    public void when_non_property_nodes_also_exist() => new GenerateSbom().ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <GenerateSBOM>true</GenerateSBOM>
          </PropertyGroup>

          <ItemGroup>
            <PackageReference Include="Microsoft.Sbom.Targets" Version="4.1.5" />
          </ItemGroup>

          <Target Name="GenerateSbomOnPublish" AfterTargets="Publish">
            <GenerateSBOM
              BuildDropPath="$(PublishDir)"
              PackageName="$(MSBuildProjectName)"
              PackageVersion="$(Version)"
              PackageSupplier="Example"
              NamespaceBaseUri="https://example.com/sbom" />
          </Target>

        </Project>
        """)
        .HasNoIssues();
}
