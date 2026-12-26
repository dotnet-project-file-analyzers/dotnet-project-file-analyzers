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
        /// Returns <see langword="null"/> when the path contains unresolved MSBuild expressions.
        /// </remarks>
        [Pure]
        public IEnumerable<IOFile>? Files(string path, IOFile current)
            => context.File.Path.Directory.Files(Resolve(path, current));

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

        /// <summary>Gets the last unconditionally defined <see cref="PropertyGroup"/> value of <paramref name="name"/>.</summary>
        [Pure]
        private string? UserDefinedProperty(string name)
        {
            if (context.File is not MsBuildProject project) return null;

            string? value = null;

            foreach (var group in project.Walk().OfType<PropertyGroup>())
            {
                if (IsConditionalOrInTarget(group)) continue;

                foreach (var child in group.Children.Where(c => string.IsNullOrEmpty(c.Condition)
                    && StringComparer.OrdinalIgnoreCase.Equals(c.Element.Name.LocalName, name)))
                {
                    value = child.Element.Value;
                }
            }
            return value;
        }

        [Pure]
        private static bool IsConditionalOrInTarget(Node node)
        {
            for (var current = node; current is not null; current = current.Parent)
            {
                if (current is Target || current.Condition is { Length: > 0 }) return true;
            }
            return false;
        }
    }
}
