using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Repo.Tests;

[TestFixture]
public static class DuplicateCodeTests
{
    private const int BlockSize = 6;

    private static readonly string[] trivialLines = ["{", "}", "};", ");", "return;", "break;"];

    [Test]
    public static void No_block_of_code_is_in_two_places()
    {
        Dictionary<string, string> firstPlace = new();
        List<string> repeats = [];
        foreach (string path in RepoFiles.Find("src", "*.cs"))
        {
            string[] lines = File.ReadAllLines(path).Select(line => line.Trim()).ToArray();
            int[] significant = Enumerable.Range(0, lines.Length).Where(index => IsSignificant(lines[index])).ToArray();
            int lastEnd = -1;
            for (int start = 0; start + BlockSize <= significant.Length; start++)
            {
                string block = string.Join("\n", significant.Skip(start).Take(BlockSize).Select(index => lines[index]));
                string place = RepoFiles.Relative(path) + ":" + (significant[start] + 1);
                if (!firstPlace.TryAdd(block, place) && start > lastEnd)
                {
                    repeats.Add(place + " repeats " + firstPlace[block]);
                    lastEnd = start + BlockSize - 1;
                }
            }
        }
        Assert.That(repeats, Is.Empty, "Move the code to its one home (docs/playbooks/reuse.md).");
    }

    private static bool IsSignificant(string line)
    {
        return line.Length > 0
            && !trivialLines.Contains(line)
            && !line.StartsWith("using ", StringComparison.Ordinal)
            && !line.StartsWith("namespace ", StringComparison.Ordinal)
            && !line.StartsWith('[');
    }
}
