using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Repo.Tests;

[TestFixture]
public static class ProjectMapTests
{
    [Test]
    public static void Each_project_is_in_the_map()
    {
        HashSet<string> mapped = ProjectMap.Read().Select(entry => entry.Name).ToHashSet();
        List<string> missing = ProjectFile.All()
            .Where(project => !mapped.Contains(project.Name))
            .Select(project => project.Name + ": add it to docs/projects.md with its reason, after its spec (docs/playbooks/plan.md)")
            .ToList();
        Assert.That(missing, Is.Empty);
    }

    [Test]
    public static void Each_project_is_in_its_folder()
    {
        Dictionary<string, ProjectEntry> map = ProjectMap.Read().ToDictionary(entry => entry.Name);
        List<string> misplaced = ProjectFile.All()
            .Where(project => map.ContainsKey(project.Name) && project.Folder != map[project.Name].Folder)
            .Select(project => project.Name + " is in " + project.Folder + ", and docs/projects.md gives " + map[project.Name].Folder)
            .ToList();
        Assert.That(misplaced, Is.Empty);
    }

    [Test]
    public static void Each_project_has_a_known_reason()
    {
        List<string> unknown = ProjectMap.Read()
            .Where(entry => !ProjectMap.Reasons.Contains(entry.Reason))
            .Select(entry => entry.Name + " has the reason \"" + entry.Reason + "\", which is not one of the five reasons of docs/projects.md")
            .ToList();
        Assert.That(unknown, Is.Empty);
    }

    [Test]
    public static void Each_project_reference_is_in_the_map()
    {
        Dictionary<string, ProjectEntry> map = ProjectMap.Read().ToDictionary(entry => entry.Name);
        List<string> forbidden = ProjectFile.All()
            .Where(project => map.ContainsKey(project.Name))
            .SelectMany(project => project.References()
                .Where(reference => !map[project.Name].References.Contains(reference))
                .Select(reference => project.Name + " references " + reference + ", which docs/projects.md does not allow"))
            .ToList();
        Assert.That(forbidden, Is.Empty);
    }

    [Test]
    public static void Each_project_is_in_the_solution()
    {
        string solution = File.ReadAllText(Path.Combine(RepoFiles.Root, "Umpire.slnx")).Replace('\\', '/');
        List<string> missing = ProjectFile.All()
            .Where(project => !solution.Contains(RepoFiles.Relative(project.Path)[1..], StringComparison.Ordinal))
            .Select(project => project.Name + ": run dotnet sln add " + RepoFiles.Relative(project.Path)[1..])
            .ToList();
        Assert.That(missing, Is.Empty);
    }

    [Test]
    public static void No_product_project_shows_its_internals()
    {
        List<string> files = RepoFiles.Find("src", "*.cs")
            .Concat(RepoFiles.Find("src", "*.csproj"))
            .Where(path => File.ReadAllText(path).Contains("InternalsVisibleTo", StringComparison.Ordinal))
            .Select(RepoFiles.Relative)
            .ToList();
        Assert.That(files, Is.Empty, "Tests use the public API (docs/projects.md).");
    }
}
