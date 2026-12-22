using System.Diagnostics;

namespace Umpire.App.Features.Compilations.Infrastructure;

internal sealed class DotnetCli
{
    public async Task<DotnetResult> RunAsync(IEnumerable<string> arguments, CancellationToken cancellationToken)
    {
        ProcessStartInfo processStartInfo = new("dotnet", arguments);
        processStartInfo.RedirectStandardOutput = true;
        using Process process = Process.Start(processStartInfo) ?? throw new InvalidOperationException("dotnet did not start.");
        string output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        return new DotnetResult(process.ExitCode, output);
    }
}
