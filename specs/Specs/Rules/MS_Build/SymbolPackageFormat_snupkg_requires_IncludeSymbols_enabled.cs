namespace Rules.MS_Build.SymbolPackageFormat_snupkg_requires_IncludeSymbols_enabled;

public class Reports
{
    [Test]
    public void on_not_defined_IncludeSymbols() => new SymbolPackageFormatSNupkgSetup()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <SymbolPackageFormat>snupkg</SymbolPackageFormat>
            <DebugType>portable</DebugType>
          </PropertyGroup>

        </Project>
        """)
        .HasIssues(Issue.WRN("Proj0220", "The <IncludeSymbols> must be 'true' when package format is 'snupkg'")
        .WithSpan(04, 04, 04, 53));

    [Test]
    public void on_IncludeSymbols_false() => new SymbolPackageFormatSNupkgSetup()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">
        
          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <SymbolPackageFormat>snupkg</SymbolPackageFormat>
            <DebugType>portable</DebugType>
            <IncludeSymbols>false</IncludeSymbols>
          </PropertyGroup>
        
        </Project>
        """)
        .HasIssues(Issue.WRN("Proj0220", "The <IncludeSymbols> must be 'true' when package format is 'snupkg'")
        .WithSpan(06, 04, 06, 42));
}

public class Guards
{
    [Test]
    [Arguments("TestProject.cs")]
    [Arguments("CompliantCSharp.cs")]
    [Arguments("CompliantCSharpPackage.cs")]
    public void Projects_without_issues(string project) => new SymbolPackageFormatSNupkgSetup()
        .ForProject(project)
        .HasNoIssues();

    [Test]
    public void on_enabled_property() => new SymbolPackageFormatSNupkgSetup()
        .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <SymbolPackageFormat>snupkg</SymbolPackageFormat>
            <DebugType>portable</DebugType>
            <IncludeSymbols>true</IncludeSymbols>
          </PropertyGroup>

        </Project>
        """)
        .HasNoIssues();

    [Test]
    public void on_development_dependency() => new SymbolPackageFormatSNupkgSetup()
       .ForInlineCsproj("""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <TargetFramework>net10.0</TargetFramework>
            <SymbolPackageFormat>snupkg</SymbolPackageFormat>
            <IncludeSymbols>false</IncludeSymbols>
            <DevelopmentDependency>true</DevelopmentDependency>
          </PropertyGroup>

        </Project>
        """)
       .HasNoIssues();
}
