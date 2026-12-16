using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Repo.Tests;

internal static class RepoFiles
{
    private static readonly string[] SkippedFolders = ["/artifacts/", "/.git/", "/bin/", "/obj/"];

    public static string Root { get; } = FindRoot();

    public static IReadOnlyList<string> Find(string folder, string pattern)
    {
        string start = Path.Combine(Root, folder);
        if (!Directory.Exists(start))
        {
            return [];
        }
        return Directory.EnumerateFiles(start, pattern, SearchOption.AllDirectories)
            .Where(path => !SkippedFolders.Any(skipped => Relative(path).Contains(skipped, StringComparison.Ordinal)))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();
    }

    public static string Relative(string path)
    {
        return "/" + Path.GetRelativePath(Root, path).Replace('\\', '/');
    }

    private static string FindRoot()
    {
        AssemblyMetadataAttribute metadata = typeof(RepoFiles).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "RepoRoot");
        return metadata.Value ?? throw new InvalidOperationException("The RepoRoot metadata has no value.");
    }
}
