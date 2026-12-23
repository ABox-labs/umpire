using System.Text.Json;
using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.App.Plugins.Dotnet.Infrastructure;

namespace ABox.Umpire.App.Features.Compilations.Infrastructure;

internal sealed class CompilerArguments(DotnetCli dotnetCli)
{
    private const string BuildFile = "CompilerArguments.proj";

    public async Task<IReadOnlyList<ProjectArguments>> ReadAsync(string folder, BuildOptions buildOptions, CancellationToken cancellationToken)
    {
        DotnetResult dotnetResult = await BuildAsync(folder, buildOptions, cancellationToken);
        int start = dotnetResult.Output.StartsWith('{') ? 0 : dotnetResult.Output.IndexOf("\n{", StringComparison.Ordinal);
        if((dotnetResult.ExitCode != 0 && !buildOptions.IgnoreErrors) || start < 0)
        {
            throw new BuildException($"The build of {folder} failed. Set umpire.build.ignore_errors = true to validate projects with compile errors.{Environment.NewLine}{dotnetResult.Output}");
        }
        return Parse(dotnetResult.Output[start..]);
    }

    private async Task<DotnetResult> BuildAsync(string folder, BuildOptions buildOptions, CancellationToken cancellationToken)
    {
        DirectoryInfo directoryInfo = Directory.CreateTempSubdirectory("umpire-");
        try
        {
            string buildFile = Path.Combine(directoryInfo.FullName, BuildFile);
            await WriteAsync(buildFile, cancellationToken);
            return await dotnetCli.RunAsync(["msbuild", buildFile, "-nologo", "-m", "-t:ReadCompilerArguments", $"-p:UmpireFolder={folder}", $"-p:UmpireIgnoreErrors={buildOptions.IgnoreErrors}", "-getItem:CompilerArgument"], cancellationToken);
        }
        finally
        {
            directoryInfo.Delete(recursive: true);
        }
    }

    private async Task WriteAsync(string buildFile, CancellationToken cancellationToken)
    {
        await using Stream stream = typeof(CompilerArguments).Assembly.GetManifestResourceStream(BuildFile)!;
        await using FileStream fileStream = File.Create(buildFile);
        await stream.CopyToAsync(fileStream, cancellationToken);
    }

    private ProjectArguments[] Parse(string output)
    {
        using JsonDocument jsonDocument = JsonDocument.Parse(output);
        return jsonDocument.RootElement.GetProperty("Items").GetProperty("CompilerArgument").EnumerateArray()
            .GroupBy(item => Text(item, "Project"), item => Text(item, "Identity"))
            .Select(arguments => new ProjectArguments(arguments.Key, arguments.ToArray()))
            .ToArray();
    }

    private string Text(JsonElement item, string property)
    {
        return item.GetProperty(property).GetString()!;
    }
}
