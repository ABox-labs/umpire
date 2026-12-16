using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Repo.Tests;

internal static class ProjectMap
{
    public static readonly string[] Reasons = ["Base", "Dependency", "Load place", "Install", "Executable"];

    public static IReadOnlyList<ProjectEntry> Read()
    {
        string[] lines = File.ReadAllLines(Path.Combine(RepoFiles.Root, "docs", "projects.md"));
        return lines
            .SkipWhile(line => line != "## Map")
            .Where(line => line.StartsWith("| `", StringComparison.Ordinal))
            .Select(Parse)
            .ToList();
    }

    private static ProjectEntry Parse(string line)
    {
        string[] cells = line.Split('|', StringSplitOptions.TrimEntries)[1..^1];
        List<string> references = cells[3] == "None"
            ? []
            : cells[3].Split(',', StringSplitOptions.TrimEntries).Select(Unquote).ToList();
        return new ProjectEntry
        {
            Name = Unquote(cells[0]),
            Folder = Unquote(cells[1]),
            Reason = cells[2],
            References = references,
        };
    }

    private static string Unquote(string cell)
    {
        return cell.Trim('`');
    }
}
