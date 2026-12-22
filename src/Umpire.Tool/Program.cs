using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Slices.ReadCompilation;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Slices.Validate;

if(args.Length != 2 || args[0] != "validate")
{
    Console.Error.WriteLine("Usage: umpire validate <project>");
    return 2;
}

Report report = await new ValidateHandler(new ReadCompilationHandler(), new LoadArchitectureHandler()).HandleAsync(new ValidateCommand(args[1]), CancellationToken.None);
foreach(Diagnostic diagnostic in report.Diagnostics)
{
    Console.WriteLine(diagnostic);
}
return report.ExitCode;
