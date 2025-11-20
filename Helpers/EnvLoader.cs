using System;
using System.Collections.Generic;
using System.IO;

namespace Lumera.Helpers;

internal static class EnvLoader
{
    private static bool _loaded;

    public static void EnsureLoaded()
    {
        if (_loaded)
            return;

        foreach (var path in GetCandidatePaths())
        {
            var file = Path.Combine(path, ".env");
            if (!File.Exists(file))
                continue;

            foreach (var line in File.ReadAllLines(file))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var trimmed = line.Trim();
                if (trimmed.StartsWith("#", StringComparison.Ordinal))
                    continue;

                var separatorIndex = trimmed.IndexOf('=');
                if (separatorIndex <= 0)
                    continue;

                var key = trimmed[..separatorIndex].Trim();
                var value = trimmed[(separatorIndex + 1)..].Trim().Trim('"');

                if (string.IsNullOrEmpty(key))
                    continue;

                if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }

            break;
        }

        _loaded = true;
    }

    private static IEnumerable<string> GetCandidatePaths()
    {
        var current = Directory.GetCurrentDirectory();
        var baseDir = AppContext.BaseDirectory ?? current;
        var projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));

        yield return current;
        yield return baseDir;
        yield return projectRoot;
    }
}
