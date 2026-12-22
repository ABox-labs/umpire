using System.Reflection;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Slices.ReadCompilation;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Slices.Validate;

namespace Umpire.Tests;

public sealed class ValidateHandlerTests
{
    [TestCase("denies")]
    [TestCase("options")]
    [TestCase("places")]
    [TestCase("relations")]
    [TestCase("traits")]
    public async Task Validate_matches_expected_findings(string testApp)
    {
        string folder = TestAppFolder(testApp);
        Report report = await Validate(Directory.GetFiles(folder, "*.csproj").Single());

        string[] findings = report.Diagnostics.Select(diagnostic => Finding(folder, diagnostic)).ToArray();

        Assert.That(findings, Is.EqualTo(File.ReadAllLines(Path.Combine(folder, "findings.txt"))));
    }

    [Test]
    public async Task Validate_gives_exit_code_1_on_error_finding()
    {
        Report report = await Validate(Path.Combine(TestAppFolder("denies"), "Denies.csproj"));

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
        return new ValidateHandler(new ReadCompilationHandler(), new LoadArchitectureHandler()).HandleAsync(new ValidateCommand(project), CancellationToken.None);
    }

    private static string Finding(string folder, Diagnostic diagnostic)
    {
        FileLinePositionSpan span = diagnostic.Location.GetLineSpan();
        string path = Path.GetRelativePath(folder, span.Path).Replace('\\', '/');
        return $"{path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}): {diagnostic.Id} {diagnostic.GetMessage()}";
    }

    private static string TestAppFolder(string testApp)
    {
        string fixtures = typeof(ValidateHandlerTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Fixtures").Value!;
        return Path.GetFullPath(Path.Combine(fixtures, testApp));
    }
}
