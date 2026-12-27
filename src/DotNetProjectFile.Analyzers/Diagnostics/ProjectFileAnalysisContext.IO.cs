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

        /// <summary>Gets a directory.</summary>
        [Pure]
        public IODirectory Directory(string path, IOFile current) => IODirectory.Parse(Resolve(path, current));

        /// <summary>Enumerates files matching <paramref name="path"/>.</summary>
        /// <remarks>
        /// Returns <see langword="null"/> when the path contains unresolved MSBuild expressions,
        /// or resolves to a list of paths.
        /// </remarks>
        [Pure]
        public IEnumerable<IOFile>? Files(string path, IOFile current)
            => Resolve(path, current) is var resolved && resolved.Contains(';')
                ? null
                : context.File.Path.Directory.Files(resolved);

        /// <summary>Resolves MSBuild property references in <paramref name="path"/>.</summary>
        /// <remarks>
        /// <c>MSBuildThisFile*</c> resolves against <paramref name="current"/> (the file
        /// containing the expression), <c>MSBuildProject*</c> against the project being
        /// analyzed. Other properties come from compiler-visible and unconditionally defined
        /// properties. Unresolvable expressions are left literal.
        /// </remarks>
        [Pure]
        public string Resolve(string path, IOFile current)
        {
            var resolved = path;
            var changed = true;
            var pass = 0;

            // Bound the number of passes to handle properties referencing other properties
            // without risking an infinite loop on cyclic definitions.
            while (resolved.Contains("$(")
                && changed
                && pass++ < 5)
            {
                changed = false;

                foreach (var expression in MsBuildExpression.ParseAll(resolved))
                {
                    if (Lookup(expression.Name, current) is { } replacement && replacement != expression.ToString())
                    {
                        resolved = resolved.Replace(expression.ToString(), replacement);
                        changed = true;
                    }
                }
            }
            return resolved;
        }

        [Pure]
        private string? Lookup(string name, IOFile current)
            => ReservedMsBuildProperties.Lookup(name, current, context.File.Path)
                ?? context.Props[name]
                ?? UserDefinedProperty(name);

        /// <summary>Gets the value of the last definition of <paramref name="name"/> in a <see cref="PropertyGroup"/>.</summary>
        /// <remarks>
        /// Returns <see langword="null"/> when that definition is conditional.
        /// </remarks>
        [Pure]
        private string? UserDefinedProperty(string name)
        {
            if (context.File is not MsBuildProject project) return null;

            string? value = null;

            foreach (var group in project.Walk().OfType<PropertyGroup>().Where(g => g.AncestorsAndSelf().OfType<Target>().None()))
            {
                foreach (var child in group.Children.Where(c => StringComparer.OrdinalIgnoreCase.Equals(c.Element.Name.LocalName, name)))
                {
                    value = child.Conditions().Any(c => c is { Length: > 0 })
                        ? null
                        : ResolveReserved(child.Element.Value, child.Project.Path);
                }
            }
            return value;
        }

        /// <summary>Resolves the reserved properties against the file that defines the property.</summary>
        [Pure]
        private string ResolveReserved(string value, IOFile definedIn)
        {
            foreach (var expression in MsBuildExpression.ParseAll(value))
            {
                if (ReservedMsBuildProperties.Lookup(expression.Name, definedIn, context.File.Path) is { } replacement)
                {
                    value = value.Replace(expression.ToString(), replacement);
                }
            }
            return value;
        }
    }
}
