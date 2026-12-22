using System.Reflection;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Slices.ReadCompilations;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Slices.Validate;

namespace Umpire.Tests;

public sealed class ValidateHandlerTests
{
    [TestCase("denies/Denies.csproj")]
    [TestCase("options/Options.csproj")]
    [TestCase("places/Places.csproj")]
    [TestCase("relations/Relations.csproj")]
    [TestCase("traits/Traits.csproj")]
    [TestCase("projects/Projects.slnx")]
    [TestCase("namespaces/Namespaces.csproj")]
    [TestCase("generation/App/App.csproj")]
    public async Task Validate_matches_expected_findings(string path)
    {
        string fullPath = TestAppPath(path);
        string folder = Path.GetDirectoryName(fullPath)!;
        Report report = await Validate(fullPath);

        string[] findings = report.Diagnostics.Select(diagnostic => Finding(folder, diagnostic)).ToArray();

        Assert.That(findings, Is.EqualTo(File.ReadAllLines(Path.Combine(folder, "findings.txt"))));
    }

    [Test]
    public async Task Validate_gives_exit_code_1_on_error_finding()
    {
        Report report = await Validate(TestAppPath("denies/Denies.csproj"));

        Assert.That(report.ExitCode, Is.EqualTo(1));
    }

    [Test]
    public void Validate_stops_without_umpireconfig()
    {
        string project = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "App.csproj");

        Assert.ThrowsAsync<FileNotFoundException>(() => Validate(project));
    }

    private static Task<Report> Validate(string project)
    {
        return new ValidateHandler(new ReadCompilationsHandler(), new LoadArchitectureHandler()).HandleAsync(new ValidateCommand(project), CancellationToken.None);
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
