using Microsoft.CodeAnalysis;

namespace Umpire.App.Features.Validation.Domain.Shared;

public sealed record Report(IReadOnlyList<Diagnostic> Diagnostics, ReportOptions ReportOptions)
{
    public int ExitCode => Diagnostics.Any(IsError) ? 1 : 0;

    private bool IsError(Diagnostic diagnostic)
    {
        return diagnostic.Severity == DiagnosticSeverity.Error
            || (ReportOptions.WarningsAsErrors && diagnostic.Severity == DiagnosticSeverity.Warning);
    }
}
