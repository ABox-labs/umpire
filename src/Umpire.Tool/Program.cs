using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadCompilations;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Slices.Validate;
using Umpire.App.Plugins.Settings.Domain.Shared;

if(args.Length is < 1 or > 2 || args[0] != "validate")
{
    Console.Error.WriteLine("Usage: umpire validate [folder]");
    return 2;
}

Report report;
try
{
    report = await new ValidateHandler(new ReadCompilationsHandler(), new LoadArchitectureHandler()).HandleAsync(new ValidateCommand(args.Length == 2 ? args[1] : Directory.GetCurrentDirectory()), CancellationToken.None);
}
catch(SettingsException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 2;
}
catch(BuildException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 2;
}
foreach(Diagnostic diagnostic in report.Diagnostics)
{
    Console.WriteLine(diagnostic);
}
return report.ExitCode;
