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

        /// <summary>Gets the resolved paths of a semicolon separated <paramref name="include"/>.</summary>
        /// <remarks>
        /// Returns no paths when the include contains unresolved MSBuild expressions.
        /// </remarks>
        [Pure]
        public IReadOnlyCollection<string> Paths(string include, IOFile current)
        {
            var resolved = Resolve(include, current);

            return resolved.Contains("$(") || resolved.Contains("@(")
                ? []
                : [.. resolved.Split(';').Select(p => p.Trim()).Where(p => p is { Length: > 0 })];
        }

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
            => Lookup(name, current, context.File is MsBuildProject project ? project.WalkBackward() : []);

        [Pure]
        private string? Lookup(string name, IOFile current, IEnumerable<Node> nodes)
            => ReservedMsBuildProperties.Lookup(name, current, context.File.Path)
                ?? context.Props[name]
                ?? UserDefinedProperty(name, nodes);

        /// <summary>Gets the last unconditionally defined <see cref="PropertyGroup"/> value of <paramref name="name"/>.</summary>
        [Pure]
        private string? UserDefinedProperty(string name, IEnumerable<Node> nodes)
        {
            var property = nodes.FirstOrDefault(node
                => node is Import { Value: null }
                || (node.Parent is PropertyGroup
                    && node.LocalName.IsMatch(name)
                    && node.AncestorsAndSelf().OfType<Target>().None()));

            // An import that could not be loaded might define the property too.
            if (property is null or Import || !IsUnconditional(property, nodes)) return null;

            // The value only depends on what is defined before the property.
            var before = nodes.SkipWhile(node => node != property).Skip(1);
            var value = property.Element.Value;

            foreach (var expression in MsBuildExpression.ParseAll(value))
            {
                if (Lookup(expression.Name, property.Project.Path, before) is not { } replacement) return null;
                value = value.Replace(expression.ToString(), replacement);
            }
            return value;
        }

        /// <summary>Returns true if neither the property nor the imports leading to it have a condition.</summary>
        [Pure]
        private static bool IsUnconditional(Node property, IEnumerable<Node> nodes)
        {
            var file = property.Project;

            foreach (var node in nodes.SkipWhile(node => node != property))
            {
                if (node == property || (node is Import import && import.Value == file))
                {
                    if (node.Conditions().Any(c => c is { Length: > 0 })) return false;
                    file = node.Project;
                }
            }
            return true;
        }
    }
}
