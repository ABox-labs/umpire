using System.Reflection;
using System.Text.Json;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Slices.ReadCompilations;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Infrastructure;
using Umpire.App.Features.Validation.Slices.Validate;

namespace Umpire.Tests;

public sealed class SarifWriterTests
{
    private static readonly string[] expectedResults = ["UMP001 error 7", "UMP001 error 7", "UMP001 error 11"];

    [Test]
    public async Task Write_gives_one_result_for_each_finding()
    {
        string fixtures = typeof(SarifWriterTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Fixtures").Value!;
        Report report = await new ValidateHandler(new ReadCompilationsHandler(), new LoadArchitectureHandler()).HandleAsync(new ValidateCommand(Path.Combine(fixtures, "denies", "Denies.csproj")), CancellationToken.None);
        using MemoryStream memoryStream = new();

        new SarifWriter().Write(report, memoryStream);

        using JsonDocument jsonDocument = JsonDocument.Parse(memoryStream.ToArray());
        JsonElement run = jsonDocument.RootElement.GetProperty("runs")[0];
        string[] results = run.GetProperty("results").EnumerateArray()
            .Select(result => $"{result.GetProperty("ruleId").GetString()} {result.GetProperty("level").GetString()} {result.GetProperty("locations")[0].GetProperty("physicalLocation").GetProperty("region").GetProperty("startLine").GetInt32()}")
            .ToArray();
        Assert.That(results, Is.EqualTo(expectedResults));
    }
}
