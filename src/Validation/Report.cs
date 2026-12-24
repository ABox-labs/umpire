using System.Text.Json.Serialization;
using ABox.Messages.Contracts;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

public sealed class Report(ValidationResult validationResult, ReportOptions reportOptions): IResponse, IExitCode
{
    [JsonIgnore]
    public IReadOnlyList<Diagnostic> Diagnostics => validationResult.Diagnostics.Select(diagnostic => IsWarningAsError(diagnostic) ? Error(diagnostic) : diagnostic).ToArray();

    public IReadOnlyList<string> Findings => Diagnostics.Select(diagnostic => diagnostic.ToString()).ToArray();

    public int ExitCode => Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : 0;

    public string Summary => $"Types checked: {validationResult.TypesChecked}. Types with no concept: {validationResult.TypesWithNoConcept}. Findings: {validationResult.Diagnostics.Count}.";

    private bool IsWarningAsError(Diagnostic diagnostic)
    {
        return reportOptions.WarningsAsErrors && diagnostic.Severity == DiagnosticSeverity.Warning;
    }

    private Diagnostic Error(Diagnostic diagnostic)
    {
        return Diagnostic.Create(diagnostic.Id, diagnostic.Descriptor.Category, diagnostic.GetMessage(), DiagnosticSeverity.Error, diagnostic.DefaultSeverity, isEnabledByDefault: true, warningLevel: 0, location: diagnostic.Location);
    }
}
