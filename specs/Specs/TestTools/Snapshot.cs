using System.IO;

namespace Specs.TestTools;

/// <summary>Minimal file-based snapshot verification.</summary>
internal static class Snapshot
{
    [AssertionMethod]
    public static Task Verify(string actual, string directory, string name)
    {
        Directory.CreateDirectory(directory);

        var verified = Path.Combine(directory, name + ".verified.txt");
        var received = Path.Combine(directory, name + ".received.txt");

        if (!File.Exists(verified))
        {
            Write(verified, actual);
            return Task.CompletedTask;
        }

        if (Normalize(actual) == Normalize(File.ReadAllText(verified)))
        {
            if (File.Exists(received))
            {
                File.Delete(received);
            }
            return Task.CompletedTask;
        }

        Write(received, actual);
        throw new IOException($"Snapshot '{verified}' does not match. Inspect '{received}'.");
    }

    private static void Write(string path, string content)
        => File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

    private static string Normalize(string content)
        => content.Replace("\r\n", "\n").Replace('\r', '\n');
}
