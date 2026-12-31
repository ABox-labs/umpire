using System.Reflection;
using ABox.Umpire.Compilations;
using ABox.Umpire.Validation;
using ABox.Umpire.Validation.Validate;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Tests;

public sealed class ValidatorTests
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
    [TestCase("uses")]
    [TestCase("options")]
    [TestCase("paths")]
    [TestCase("places")]
    [TestCase("unplaced")]
    [TestCase("relations")]
    [TestCase("levels")]
    [TestCase("passon")]
    [TestCase("separate")]
    [TestCase("roots/Default")]
    [TestCase("roots/Setting")]
    [TestCase("nesting")]
    [TestCase("inheritance")]
    [TestCase("messages")]
    [TestCase("leaves")]
    [TestCase("realtypes")]
    [TestCase("defaults")]
    [TestCase("counts")]
    [TestCase("exact")]
    [TestCase("types")]
    [TestCase("chains")]
    [TestCase("kinds")]
    [TestCase("generics")]
    [TestCase("appdata")]
    [TestCase("contents")]
    [TestCase("placetraits")]
    [TestCase("razor")]
    [TestCase("projects")]
    [TestCase("solution")]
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

        Assert.That(report.Summary, Is.EqualTo("Types checked: 2. Types not checked: 3. Findings: 2."));
    }

    [Test]
    public void Validate_stops_on_build_error()
    {
        Assert.That(async () => await Validate(TestAppPath("builderrors/Features")), Throws.TypeOf<BuildException>());
    }

    [Test]
    public void Validate_refuses_a_type_filter_before_a_place_evaluator()
    {
        Assert.That(async () => await Validate(TestAppPath("refused")), Throws.ArgumentException.With.Message.StartsWith("Slices(Own or Sealed) selects types, but Has Handler checks a place."));
    }

    [Test]
    public async Task Validate_stops_without_umpireconfig()
    {
        Report report = await Validate(TemporaryFolder());

        Assert.That(report.ExitCode, Is.EqualTo(2));
    }

    [TestCase("umpire.report.warnings_as_error = true", "(2): unknown key 'umpire.report.warnings_as_error'. Nearest key: 'umpire.report.warnings_as_errors'.")]
    [TestCase("umpire.report.warnings_as_errors = maybe", "(2): bad value 'maybe' for key 'umpire.report.warnings_as_errors'. Valid values: true, false.")]
    [TestCase("umpire.architecture.default_use = none", "(2): bad value 'none' for key 'umpire.architecture.default_use'. Valid values: allowed, denied.")]
    public async Task Validate_stops_on_bad_setting(string line, string message)
    {
        string folder = TemporaryFolder();
        File.WriteAllLines(Path.Combine(folder, ".umpireconfig"), ["[*]", line]);

        Report report = await Validate(folder);

        using(Assert.EnterMultipleScope())
        {
            Assert.That(report.Summary, Is.EqualTo(Path.Combine(folder, ".umpireconfig") + message));
            Assert.That(report.ExitCode, Is.EqualTo(2));
        }
    }

    private string TemporaryFolder()
    {
        string folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())).FullName;
        folders.Add(folder);
        return folder;
    }

    private static async Task<Report> Validate(string folder)
    {
        return await new Validator().Validate(folder);
    }

    private static string Finding(string folder, Diagnostic diagnostic)
    {
        FileLinePositionSpan span = diagnostic.Location.GetLineSpan();
        string path = Path.IsPathRooted(span.Path) ? Path.GetRelativePath(folder, span.Path).Replace('\\', '/') : span.Path;
        return $"{path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}): {diagnostic.Id} {diagnostic.GetMessage()}";
    }

    private static string TestAppPath(string path)
    {
        string fixtures = typeof(ValidatorTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Fixtures").Value!;
        return Path.GetFullPath(Path.Combine(fixtures, path));
    }
}
