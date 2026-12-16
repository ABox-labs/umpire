using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Repo.Tests;

[TestFixture]
public static class BuildFileTests
{
    private static readonly string[] AllowedBuildFiles = ["/Directory.Build.props", "/Directory.Packages.props"];

    [Test]
    public static void Only_the_allowed_build_files_exist()
    {
        List<string> extra = RepoFiles.Find("", "*.props")
            .Concat(RepoFiles.Find("", "*.targets"))
            .Select(RepoFiles.Relative)
            .Where(path => !AllowedBuildFiles.Contains(path))
            .ToList();
        Assert.That(extra, Is.Empty, "A custom build file needs a decision entry in docs/decisions.md (docs/playbooks/platform.md).");
    }

    [Test]
    public static void No_build_condition_selects_a_project_by_name()
    {
        List<string> files = RepoFiles.Find("", "*.props")
            .Concat(RepoFiles.Find("", "*.targets"))
            .Concat(RepoFiles.Find("", "*.csproj"))
            .Where(path => File.ReadAllText(path).Contains("MSBuildProjectName", StringComparison.Ordinal))
            .Select(RepoFiles.Relative)
            .ToList();
        Assert.That(files, Is.Empty, "Put a setting in the project file that needs it (docs/playbooks/platform.md).");
    }
}
