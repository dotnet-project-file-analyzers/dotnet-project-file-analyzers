#pragma warning disable CA2231 // Overload operator equals on overriding value type Equals
#pragma warning disable S1210 // "Equals" and the comparison operators should be overridden when implementing "IComparable"

using System.ComponentModel;
using System.IO;

namespace DotNetProjectFile.IO;

/// <summary>Represents an (IO) directory.</summary>
[TypeConverter(typeof(Conversion.IODirectoryConverter))]
public readonly struct IODirectory : IEquatable<IODirectory>, IFormattable, IComparable<IODirectory>
{
    /// <summary>Represents none/an empty path.</summary>
    public static readonly IODirectory Empty;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly string[]? _parts;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string[] Parts => _parts ?? [];

    internal IODirectory(string[] paths) => _parts = paths;

    /// <summary>Indicates that directory does not repersents <see cref="Empty"/>.</summary>
    public bool HasValue => Parts is { Length: > -0 };

    /// <summary>Creates a <see cref="DirectoryInfo"/> based on the path.</summary>
    public DirectoryInfo? Info
    {
        get
        {
            if (!HasValue) return null;
            try
            {
                return new(ToString());
            }
            catch
            {
                return null;
            }
        }
    }

    /// <inheritdoc cref="DirectoryInfo.Exists" />
    public bool Exists => Info?.Exists ?? false;

    /// <inheritdoc cref="FileSystemInfo.LastWriteTime" />
    public DateTime? LastWriteTime => Get<DateTime?>(static info => info.LastWriteTime);

    /// <inheritdoc cref="FileSystemInfo.LastWriteTimeUtc" />
    public DateTime? LastWriteTimeUtc => Get<DateTime?>(static info => info.LastWriteTimeUtc);

    /// <inheritdoc cref="FileSystemInfo.LastAccessTime" />
    public DateTime? LastAccessTime => Get<DateTime?>(static info => info.LastAccessTime);

    /// <inheritdoc cref="FileSystemInfo.LastAccessTimeUtc" />
    public DateTime? LastAccessTimeUtc => Get<DateTime?>(static info => info.LastAccessTimeUtc);

    private T? Get<T>(Func<DirectoryInfo, T> getter)
    {
        if (Info is null)
        {
            return default;
        }

        try
        {
            return getter(Info);
        }
        catch
        {
            return default;
        }
    }

    /// <summary>Gets the parent directory.</summary>
    public IODirectory Parent
        => HasValue
            ? new([.. Parts.Take(Parts.Length - 1)])
            : throw new InvalidOperationException("Path is empty");

    /// <summary>Creates a new sub directory.</summary>
    public IODirectory SubDirectory(params string[] paths)
        => Parts.Length == 0
            ? new(IOPath.Split(paths))
            : new(IOPath.Split(_parts.Concat(paths)));

    /// <summary>Gets the sub directories.</summary>
    public IEnumerable<IODirectory>? SubDirectories(string path = ".")
    {
        try
        {
            return IterateDirectories(path)?.Select(f => Parse(f.FullName));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Creates a new file.</summary>
    public IOFile File(params string[] paths)
        => Parts.Length == 0
            ? new(IOPath.Split(paths))
            : new(IOPath.Split(_parts.Concat(paths)));

    public IEnumerable<IOFile>? Files(string path = ".")
    {
        try
        {
            return IterateFiles(path)?.Select(f => IOFile.Parse(f.FullName));
        }
        catch
        {
            return null;
        }
    }

    public IEnumerable<IODirectory> AncestorsAndSelf()
    {
        var current = this;

        while (current.HasValue)
        {
            yield return current;
            current = current.Parent;
        }
    }

    /// <summary>Gets the deepest directory that is shared with the other directory.</summary>
    /// <remarks>
    /// Returns <see cref="Empty"/> if nothing is shared.
    /// </remarks>
    [Pure]
    public IODirectory SharedWith(IODirectory other) => new(IOPath.Shared(Parts, other.Parts));

    public void Create()
        => Info?.Create();

    /// <summary>Gets the name of the directory.</summary>
    public string Name
        => Parts.Length == 0
            ? string.Empty
            : Parts[^1];

    /// <inheritdoc />
    public int CompareTo(IODirectory other) => string.Compare(ToString(), other.ToString(), true);

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj)
        => obj is IODirectory other && Equals(other);

    /// <inheritdoc />
    public bool Equals(IODirectory other) => Equals(other, IOPath.IsCaseSensitive);

    public bool Equals(IODirectory other, bool caseSensitive)
        => IOPath.Equals(Parts, other.Parts, caseSensitive);

    /// <inheritdoc />
    public override int GetHashCode() => IOPath.GetHashCode(Parts);

    /// <inheritdoc />
    public override string ToString() => ToString(null, null);

    public string ToString(string? format) => ToString(format, null);

    /// <inheritdoc />
    public string ToString(string? format, IFormatProvider? formatProvider) => IOPath.ToString(Parts, format, formatProvider);

    public static IODirectory Parse(string? str)
        => str?.Trim() is { Length: > 0 } trimmed
            ? new(IOPath.Split([trimmed]))
            : Empty;

    [Pure]
    private IEnumerable<FileInfo>? IterateFiles(string path)
        => Iterate(path, static (d, l) => d.EnumerateFiles(l));

    [Pure]
    private IEnumerable<DirectoryInfo>? IterateDirectories(string path)
        => Iterate(path, static (d, l) => d.EnumerateDirectories(l));

    [Pure]
    private IEnumerable<T>? Iterate<T>(string path, Func<DirectoryInfo, string, IEnumerable<T>> enumerate)
    {
        // Unresolved MSBuild expressions cannot be translated to a file system path.
        if (path.Contains("$(")
            || path.Contains("@(")
            || Info is null) return null;

        var start = Info;
        var parts = Split(path);

        // Absolute paths (such as 'C:\dir\file.csproj') are not relative to this directory.
        if (Path.IsPathRooted(path) && Path.GetPathRoot(path) is { Length: > 0 } pathRoot)
        {
            var shared = SharedWith(new IOFile(parts).Directory);

            // Start at the shared directory: the ones above it might not be accessible.
            if (shared.Parts.Length > Parse(pathRoot).Parts.Length)
            {
                start = new(shared.ToString());
                parts = [.. parts.Skip(shared.Parts.Length)];
            }
            else
            {
                start = new(pathRoot);
                parts = Split(path[pathRoot.Length..]);
            }
        }

        IEnumerable<DirectoryInfo> enumerator = new RootDirectory(start);

        foreach (var part in parts.Take(parts.Length - 1))
        {
            if (part is "." or "")
            {
                // keep current.
            }
            else
            {
                enumerator = part switch
                {
                    ".." when enumerator is RootDirectory root => root.Parent,
                    ".." => enumerator.Select(d => d.Parent!),
                    // Each step enumerates its source only once; a named part replaces (not extends) the current set.
                    "**" => enumerator.SelectMany(d => d.EnumerateDirectories("*", SearchOption.AllDirectories).Prepend(d)),
                    _ => enumerator.SelectMany(d => d.EnumerateDirectories(part, SearchOption.TopDirectoryOnly)),
                };
            }
        }

        var last = parts[^1];

        return enumerator
            .Where(d => d is { Exists: true })
            .SelectMany(d => enumerate(d, last));
    }

    /// <summary>Splits the path into parts.</summary>
    /// <remarks>
    /// A trailing slash refers to the content of the directory, and is kept as an empty part.
    /// </remarks>
    [Pure]
    private static string[] Split(string path)
        => path is [.., '/' or '\\']
            ? [.. IOPath.Split([path]), string.Empty]
            : IOPath.Split([path]);

    private sealed class RootDirectory(DirectoryInfo root) : IEnumerable<DirectoryInfo>
    {
        private readonly DirectoryInfo Root = root;

        public RootDirectory Parent => new(Root.Parent);

        [Pure]
        public IEnumerator<DirectoryInfo> GetEnumerator() { yield return Root; }

        [Pure]
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
