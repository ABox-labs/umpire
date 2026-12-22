using Microsoft.CodeAnalysis;

namespace Umpire.App.Features.Validation.Domain.Shared;

public sealed record Report(IReadOnlyList<Diagnostic> Diagnostics)
{
    public int ExitCode => Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : 0;
}
