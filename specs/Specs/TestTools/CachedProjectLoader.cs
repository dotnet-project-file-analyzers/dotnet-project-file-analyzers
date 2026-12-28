using Buildalyzer;
using Buildalyzer.Environment;
using Buildalyzer.IO;
using Buildalyzer.Workspaces;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;

namespace Specs.TestTools;

internal static class CachedProjectLoader
{
    private static readonly ConcurrentDictionary<string, Entry> projectCache = new();
    private static readonly Lock projectCacheLock = new();

    private sealed class Entry(FileInfo file)
    {
        // Used for exponential back-off when IO exceptions occur due to conflicts in file access.
        private readonly Random rnd = new(file.GetHashCode());

        private readonly Lock locker = new();

        public Project Value
        {
            get
            {
                if (field is { })
                {
                    return field;
                }

                lock (locker)
                {
                    if (field is not { })
                    {
                        field = TryLoad();
                    }

                    return field;
                }
            }
        }

        private Project TryLoad()
        {
            var waited = 0;

            // Retry a few times (with random back-off) to read the file.
            // Very rarely this fails due to conflicts. Most of the time,
            // it will succeed on first try.

            while (true)
            {
                try
                {
                    return LoadProject(file);
                }
                catch (IOException)
                {
                    if (waited >= 10_000)
                    {
                        throw;
                    }

                    var wait = rnd.Next(1, 201);
                    waited += wait;
                    Thread.Sleep(wait);
                }
            }
        }

        private static Project LoadProject(FileInfo file)
        {
            // Projects in temporary folders fall back to the user's global NuGet.config.
            // Disable auditing so unreachable/unauthorized sources do not emit NU1900
            // warnings that fail restore when TreatWarningsAsErrors is set.
            var environmentOptions = new EnvironmentOptions();
            environmentOptions.GlobalProperties["NuGetAudit"] = "false";

            var manager = new AnalyzerManager();
            var analyzer = manager.GetProject(IOPath.Parse(file.FullName))!;
            var result = analyzer.Build(environmentOptions).First();
            return result.GetWorkspace(addProjectReferences: false).CurrentSolution.Projects.Single();
        }
    }

    public static Project Load(FileInfo file)
    {
        var key = file.FullName;

        if (projectCache.TryGetValue(key, out var project))
        {
            return project.Value;
        }

        lock (projectCacheLock)
        {
            if (!projectCache.TryGetValue(key, out project))
            {
                project = new Entry(file);
                projectCache[key] = project;
            }
        }

        return project.Value;
    }
}
