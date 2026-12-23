using System.Reflection;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadSolution;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Slices.Validate;
using Umpire.App.Plugins.Settings.Domain.Shared;

namespace Umpire.Tests;

public sealed class ValidateHandlerTests
{
    private readonly List<string> folders = new();

    [TearDown]
    public void DeleteFolders()
    {
        foreach(string folder in folders)
        {
            Directory.Delete(folder, recursive: true);
        }
        folders.Clear();
    }

    [TestCase("denies")]
    [TestCase("options")]
    [TestCase("paths")]
    [TestCase("places")]
    [TestCase("relations")]
    [TestCase("traits")]
    [TestCase("projects")]
    [TestCase("settings")]
    [TestCase("frameworks")]
    [TestCase("concepts")]
    [TestCase("generation/App")]
    [TestCase("packages/App")]
    [TestCase("builderrors")]
    public async Task Validate_matches_expected_findings(string path)
    {
        string folder = TestAppPath(path);
        Report report = await Validate(folder);

        string[] findings = report.Diagnostics.Select(diagnostic => Finding(folder, diagnostic)).ToArray();

        using(Assert.EnterMultipleScope())
        {
            Assert.That(findings, Is.EqualTo(File.ReadAllLines(Path.Combine(folder, "findings.txt"))));
            Assert.That(report.ExitCode, Is.EqualTo(report.Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : 0));
        }
    }

    [Test]
    public async Task Summary_counts_types_and_findings()
    {
        Report report = await Validate(TestAppPath("denies"));

        Assert.That(report.Summary, Is.EqualTo("Types checked: 2. Types with no concept: 3. Findings: 3."));
    }

    [Test]
    public void Validate_stops_on_build_error()
    {
        Assert.ThrowsAsync<BuildException>(() => Validate(TestAppPath("builderrors/Features")));
    }

    [Test]
    public void Validate_stops_without_umpireconfig()
    {
        Assert.ThrowsAsync<SettingsException>(() => Validate(TemporaryFolder()));
    }

    [TestCase("umpire.report.warnings_as_error = true", "(2): unknown key 'umpire.report.warnings_as_error'. Nearest key: 'umpire.report.warnings_as_errors'.")]
    [TestCase("umpire.report.warnings_as_errors = maybe", "(2): bad value 'maybe' for key 'umpire.report.warnings_as_errors'. Valid values: true, false.")]
    [TestCase("umpire.architecture.relation = none", "(2): bad value 'none' for key 'umpire.architecture.relation'. Valid values: allowed, denied.")]
    public void Validate_stops_on_bad_setting(string line, string message)
    {
        string folder = TemporaryFolder();
        File.WriteAllLines(Path.Combine(folder, ".umpireconfig"), ["[*]", line]);

        SettingsException? exception = Assert.ThrowsAsync<SettingsException>(() => Validate(folder));

        Assert.That(exception?.Message, Is.EqualTo(Path.Combine(folder, ".umpireconfig") + message));
    }

    private string TemporaryFolder()
    {
        string folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())).FullName;
        folders.Add(folder);
        return folder;
    }

    private static Task<Report> Validate(string folder)
    {
        return new ValidateHandler(new ReadSolutionHandler(), new LoadArchitectureHandler()).HandleAsync(new ValidateCommand(folder), CancellationToken.None);
    }

    private static string Finding(string folder, Diagnostic diagnostic)
    {
        FileLinePositionSpan span = diagnostic.Location.GetLineSpan();
        string path = Path.IsPathRooted(span.Path) ? Path.GetRelativePath(folder, span.Path).Replace('\\', '/') : span.Path;
        return $"{path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}): {diagnostic.Id} {diagnostic.GetMessage()}";
    }

    private static string TestAppPath(string path)
    {
        string fixtures = typeof(ValidateHandlerTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Fixtures").Value!;
        return Path.GetFullPath(Path.Combine(fixtures, path));
    }
}
