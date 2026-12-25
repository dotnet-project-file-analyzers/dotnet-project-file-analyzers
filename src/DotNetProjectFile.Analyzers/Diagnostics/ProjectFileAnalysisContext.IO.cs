namespace DotNetProjectFile.Diagnostics;

public readonly partial struct ProjectFileAnalysisContext<TFile>
{
    /// <summary>Gets the IO context of the analysis.</summary>
    public IOContext IO => new(this);

    /// <summary>IO Context.</summary>
    public readonly struct IOContext(ProjectFileAnalysisContext<TFile> context)
    {
        /// <summary>Gets a file.</summary>
        [Pure]
        public IOFile File(string path, IOFile current) => IOFile.Parse(Resolve(path, current));

        /// <summary>Gets a file.</summary>
        [Pure]
        public IODirectory Directory(string path, IOFile current) => IODirectory.Parse(Resolve(path, current));

        /// <summary>Resolves the path.</summary>
        /// <remarks>
        /// Known properties are replaced.
        /// </remarks>
        [Pure]
        private string Resolve(string path, IOFile current)
        {
            var resolved = path;

            foreach (var expresssion in MsBuildExpression.ParseAll(path))
            {
                var replacement = expresssion.Name switch
                {
                    // current file
                    "MSBuildThisFileFullPath" => current.ToString(),
                    "MSBuildThisFileDirectory" => current.Directory.ToString(),
                    "MSBuildThisFile" => current.Name,
                    "MSBuildThisFileName" => current.NameWithoutExtension,
                    "MSBuildThisFileExtension" => current.Extension,

                    // MSBuild project.
                    "MSBuildProjectFullPath" => context.File.Path.ToString(),
                    "MSBuildProjectDirectory" => context.File.Path.Directory.ToString(),
                    "MSBuildProjectFile" => context.File.Path.Name,
                    "MSBuildProjectName" => context.File.Path.NameWithoutExtension,
                    "MSBuildProjectExtension" => context.File.Path.Extension,
                    _ => context.Props[expresssion],
                };

                if (replacement is { })
                {
                    resolved = resolved.Replace(expresssion.ToString(), replacement);
                }
            }
            return resolved;
        }
    }
}
