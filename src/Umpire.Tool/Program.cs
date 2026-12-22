using Microsoft.CodeAnalysis;
using Umpire.Engine.App.Features.Validation.Domain.Shared;
using Umpire.Engine.App.Features.Validation.Slices.Validate;

if (args.Length != 2 || args[0] != "validate")
{
    Console.Error.WriteLine("Usage: umpire validate <project>");
    return 2;
}

Report report = await new ValidateHandler().HandleAsync(new ValidateCommand(args[1]), CancellationToken.None);
foreach (Diagnostic diagnostic in report.Diagnostics)
{
    Console.WriteLine(diagnostic);
}
return report.ExitCode;
