using System.Reflection;
using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Slices.ReadCompilation;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Slices.Validate;

namespace Umpire.Tests;

public sealed class ValidateHandlerTests
{
    private static readonly string deniesFolder = Path.GetFullPath(Path.Combine(FixturesFolder(), "denies"));

    [Test]
    public async Task Validate_matches_expected_findings()
    {
        Report report = await Validate();

        string[] findings = report.Diagnostics.Select(Finding).ToArray();

        Assert.That(findings, Is.EqualTo(File.ReadAllLines(Path.Combine(deniesFolder, "findings.txt"))));
    }

    [Test]
    public async Task Validate_gives_exit_code_1_on_error_finding()
    {
        Report report = await Validate();

        Assert.That(report.ExitCode, Is.EqualTo(1));
    }

    [Test]
    public void Validate_stops_without_umpireconfig()
    {
        string project = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "App.csproj");

        Assert.ThrowsAsync<FileNotFoundException>(() => Validate(project));
    }

    private static Task<Report> Validate()
    {
        return Validate(Path.Combine(deniesFolder, "Denies.csproj"));
    }

    private static Task<Report> Validate(string project)
    {
        return new ValidateHandler(new ReadCompilationHandler(), new LoadArchitectureHandler()).HandleAsync(new ValidateCommand(project), CancellationToken.None);
    }

    private static string Finding(Diagnostic diagnostic)
    {
        FileLinePositionSpan span = diagnostic.Location.GetLineSpan();
        string path = Path.GetRelativePath(deniesFolder, span.Path).Replace('\\', '/');
        return $"{path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}): {diagnostic.Id} {diagnostic.GetMessage()}";
    }

    private static string FixturesFolder()
    {
        return typeof(ValidateHandlerTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Fixtures").Value!;
    }
}
