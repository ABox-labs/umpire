using System.Diagnostics;
using System.Text.Json;
using Microsoft.CodeAnalysis.CSharp;

namespace Umpire.Engine.App.Plugins.Compilations.Infrastructure;

internal static class CompilerArguments
{
    public static async Task<CSharpCommandLineArguments> ReadAsync(string project, CancellationToken cancellationToken)
    {
        ProcessStartInfo processStartInfo = new ProcessStartInfo("dotnet");
        processStartInfo.ArgumentList.Add("build");
        processStartInfo.ArgumentList.Add(project);
        processStartInfo.ArgumentList.Add("-t:Build");
        processStartInfo.ArgumentList.Add("-p:ProvideCommandLineArgs=true");
        processStartInfo.ArgumentList.Add("-p:NonExistentFile=umpire-validate");
        processStartInfo.ArgumentList.Add("-getItem:CscCommandLineArgs");
        processStartInfo.RedirectStandardOutput = true;
        using Process process = Process.Start(processStartInfo) ?? throw new InvalidOperationException("dotnet did not start.");
        string output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(output);
        }
        using JsonDocument jsonDocument = JsonDocument.Parse(output);
        string[] arguments = jsonDocument.RootElement.GetProperty("Items").GetProperty("CscCommandLineArgs").EnumerateArray()
            .Select(item => item.GetProperty("Identity").GetString() ?? string.Empty)
            .ToArray();
        return CSharpCommandLineParser.Default.Parse(arguments, Path.GetDirectoryName(Path.GetFullPath(project)), sdkDirectory: null);
    }
}
