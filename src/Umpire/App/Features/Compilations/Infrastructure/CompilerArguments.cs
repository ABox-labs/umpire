using System.Text.Json;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.App.Features.Compilations.Infrastructure;

internal sealed class CompilerArguments(DotnetCli dotnetCli)
{
    public async Task<CSharpCommandLineArguments> ReadAsync(string project, BuildOptions buildOptions, CancellationToken cancellationToken)
    {
        DotnetResult dotnetResult = await dotnetCli.RunAsync(["build", project, "-t:Build", "-p:ProvideCommandLineArgs=true", "-p:NonExistentFile=umpire-validate", "-getItem:CscCommandLineArgs"], cancellationToken);
        int start = dotnetResult.Output.StartsWith('{') ? 0 : dotnetResult.Output.IndexOf("\n{", StringComparison.Ordinal);
        if((dotnetResult.ExitCode != 0 && !buildOptions.IgnoreErrors) || start < 0)
        {
            throw new BuildException($"The build of {project} failed. Set umpire.build.ignore_errors = true to validate a project with compile errors.{Environment.NewLine}{dotnetResult.Output}");
        }
        using JsonDocument jsonDocument = JsonDocument.Parse(dotnetResult.Output[start..]);
        string[] arguments = jsonDocument.RootElement.GetProperty("Items").GetProperty("CscCommandLineArgs").EnumerateArray()
            .Select(item => item.GetProperty("Identity").GetString() ?? string.Empty)
            .ToArray();
        return CSharpCommandLineParser.Default.Parse(arguments, Path.GetDirectoryName(Path.GetFullPath(project)), sdkDirectory: null);
    }
}
