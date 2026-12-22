using Microsoft.CodeAnalysis;

namespace Umpire.App.Features.Validation.Domain.Shared;

public sealed class Report(IReadOnlyList<Diagnostic> diagnostics, ReportOptions reportOptions)
{
    public IReadOnlyList<Diagnostic> Diagnostics => diagnostics.Select(diagnostic => IsWarningAsError(diagnostic) ? Error(diagnostic) : diagnostic).ToArray();

    public int ExitCode => Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : 0;

    private bool IsWarningAsError(Diagnostic diagnostic)
    {
        return reportOptions.WarningsAsErrors && diagnostic.Severity == DiagnosticSeverity.Warning;
    }

    private Diagnostic Error(Diagnostic diagnostic)
    {
        return Diagnostic.Create(diagnostic.Id, diagnostic.Descriptor.Category, diagnostic.GetMessage(), DiagnosticSeverity.Error, diagnostic.DefaultSeverity, isEnabledByDefault: true, warningLevel: 0, location: diagnostic.Location);
    }
}
