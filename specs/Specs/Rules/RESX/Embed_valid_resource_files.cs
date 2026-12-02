namespace Rules.RESX.Embed_valid_resource_files;

public class Reports
{
    [Test]
    [Skip("XML is not added as embedded resource anymore.")]
    public void no_XML()
        => new Resx.EmbedValidResourceFiles()
        .ForProject("ResxNoXml.cs")
        .HasIssue(
            Issue.WRN("Proj2000", "Resource file contains no XML."));

    [Test]
    public void missing_headers()
        => new Resx.EmbedValidResourceFiles()
        .ForProject("ResxNoHeaders.cs")
        .HasIssues(
            Issue.ERR("Proj2000", """Resource file misses <resheader name="resmimetype"> with value "text/microsoft-resx"."""),
            Issue.ERR("Proj2000", """Resource file misses <resheader name="reader"> with value "System.Resources.ResXResourceReader"."""),
            Issue.ERR("Proj2000", """Resource file misses <resheader name="writer"> with value "System.Resources.ResXResourceWriter"."""));
}

public class Guards
{
    [Test]
    [Arguments("CompliantCSharp.cs")]
    public void sorted_data(string project)
         => new Resx.EmbedValidResourceFiles()
        .ForProject(project)
        .HasNoIssues();
}
