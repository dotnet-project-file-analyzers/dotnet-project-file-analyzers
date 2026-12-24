using DotNetProjectFile.Caching;
using DotNetProjectFile.IO;
using Qowaiv.TestTools.IO;
using System.IO;

namespace Caching.FileCache_specs;

public class TryGetOrUpdate
{
    [Test]
    public async Task Adds_new_entry()
    {
        using var directory = new TemporaryDirectory();
        var file = directory.CreateFile("data.txt");
        await File.WriteAllTextAsync(file.FullName, "Hello, World!");
        var cache = new FileCache<Entry>();
        cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry());
        cache.Count.Should().Be(1);
    }

    [Test]
    public void Skips_empty_paths()
    {
        var cache = new FileCache<Entry>();
        cache.TryGetOrUpdate(IOFile.Empty, p => new Entry());
        cache.Count.Should().Be(0);
    }

    [Test]
    public async Task Keeps_existing_entry_when_file_has_same_LastWriteTimeUtc()
    {
        using var directory = new TemporaryDirectory();
        var file = directory.CreateFile("data.txt");
        await File.WriteAllTextAsync(file.FullName, "Hello, World!");

        var cache = new FileCache<Entry>();
        cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry());
        cache.Count.Should().Be(1);

        var result = cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry(17));
        cache.Count.Should().Be(1);
        result.Should().Be(new Entry(42));
    }

    [Test]
    public async Task Updates_existing_entry()
    {
        using var directory = new TemporaryDirectory();
        var file = directory.CreateFile("data.txt");
        await File.WriteAllTextAsync(file.FullName, "Hello, World!");

        var cache = new FileCache<Entry>();
        cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry());
        cache.Count.Should().Be(1);

        using var writer = File.AppendText(file.FullName);
        await writer.WriteAsync('.');
        await writer.FlushAsync();

        var result = cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry(17));
        cache.Count.Should().Be(1);
        result.Should().Be(new Entry(17));
    }

    [Test]
    public async Task Updates_existing_entry_when_length_changes_but_write_time_is_equal()
    {
        using var directory = new TemporaryDirectory();
        var file = directory.CreateFile("data.txt");
        await File.WriteAllTextAsync(file.FullName, "Hello, World!");
        var stamp = File.GetLastWriteTimeUtc(file.FullName);

        var cache = new FileCache<Entry>();
        cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry());
        cache.Count.Should().Be(1);

        await File.WriteAllTextAsync(file.FullName, "Hello, World! Extended.");
        File.SetLastWriteTimeUtc(file.FullName, stamp);

        var result = cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry(17));
        cache.Count.Should().Be(1);
        result.Should().Be(new Entry(17));
    }

    [Test]
    public async Task Remove_existing_entry_when_transform_fails()
    {
        using var directory = new TemporaryDirectory();
        var file = directory.CreateFile("data.txt");
        await File.WriteAllTextAsync(file.FullName, "Hello, World!");

        var cache = new FileCache<Entry>();
        cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => new Entry());
        cache.Count.Should().Be(1);

        using var writer = File.AppendText(file.FullName);
        await writer.WriteAsync('.');
        await writer.FlushAsync();

        var result = cache.TryGetOrUpdate(IOFile.Parse(file.FullName), p => null);
        cache.Count.Should().Be(0);
        result.Should().BeNull();
    }
}

file sealed record Entry(int Value = 42);
