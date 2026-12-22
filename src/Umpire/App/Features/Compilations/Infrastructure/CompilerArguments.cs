using System.Text.Json;
using Microsoft.CodeAnalysis.CSharp;

namespace Umpire.App.Features.Compilations.Infrastructure;

internal sealed class CompilerArguments(DotnetCli dotnetCli)
{
    public async Task<CSharpCommandLineArguments> ReadAsync(string project, CancellationToken cancellationToken)
    {
        string output = await dotnetCli.RunAsync(["build", project, "-t:Build", "-p:ProvideCommandLineArgs=true", "-p:NonExistentFile=umpire-validate", "-getItem:CscCommandLineArgs"], cancellationToken);
        using JsonDocument jsonDocument = JsonDocument.Parse(output);
        string[] arguments = jsonDocument.RootElement.GetProperty("Items").GetProperty("CscCommandLineArgs").EnumerateArray()
            .Select(item => item.GetProperty("Identity").GetString() ?? string.Empty)
            .ToArray();
        return CSharpCommandLineParser.Default.Parse(arguments, Path.GetDirectoryName(Path.GetFullPath(project)), sdkDirectory: null);
    }
}
