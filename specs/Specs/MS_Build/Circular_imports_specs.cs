namespace Rules.MS_Build.Circular_imports_specs;

public class Circular_imports
{
    [Test]
    public void with_file_importing_itself() => new DefineOutputType()
        .ForInlineCsproj(Csproj)
        .WithFile("First.props", """
            <Project>
              <Import Project="First.props" />
            </Project>
            """)
        .HasIssue(Issue.WRN("Proj0010", "Define the <OutputType> node explicitly").WithSpan(0, 0, 0, 32));

    [Test]
    public void with_files_importing_each_other() => new DefineOutputType()
        .ForInlineCsproj(Csproj)
        .WithFile("First.props", """
            <Project>
              <Import Project="Second.props" />
            </Project>
            """)
        .WithFile("Second.props", """
            <Project>
              <Import Project="First.props" />
            </Project>
            """)
        .HasIssue(Issue.WRN("Proj0010", "Define the <OutputType> node explicitly").WithSpan(0, 0, 0, 32));

    [Test]
    public void resolve_properties() => new DefineOutputType()
        .ForInlineCsproj(Csproj)
        .WithFile("First.props", """
            <Project>
              <Import Project="Second.props" />
            </Project>
            """)
        .WithFile("Second.props", """
            <Project>
              <PropertyGroup>
                <OutputType>Library</OutputType>
              </PropertyGroup>
              <Import Project="First.props" />
            </Project>
            """)
        .HasNoIssues();

    [Test]
    public void detect_failing_imports() => new DefineOutputType()
        .ForInlineCsproj(Csproj)
        .WithFile("First.props", """
            <Project>
              <Import Project="Second.props" />
            </Project>
            """)
        .WithFile("Second.props", """
            <Project>
              <Import Project="First.props" />
              <Import Project="Missing.props" Condition="Exists('Missing.props')" />
            </Project>
            """)
        .HasNoIssues();

    private const string Csproj = """
        <Project Sdk="Microsoft.NET.Sdk">
          <Import Project="First.props" />
          <PropertyGroup>
            <TargetFramework>net11.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;
}
