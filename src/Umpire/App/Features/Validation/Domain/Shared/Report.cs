using System.Text.Json.Serialization;
using ABox.Messages.Contracts;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Validation.Domain.Shared;

public sealed class Report(CheckResult checkResult, ReportOptions reportOptions): IResponse, IExitCode
{
    [JsonIgnore]
    public IReadOnlyList<Diagnostic> Diagnostics => checkResult.Diagnostics.Select(diagnostic => IsWarningAsError(diagnostic) ? Error(diagnostic) : diagnostic).ToArray();

    public IReadOnlyList<string> Findings => Diagnostics.Select(diagnostic => diagnostic.ToString()).ToArray();

    public int ExitCode => Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : 0;

    public string Summary => $"Types checked: {checkResult.TypesChecked}. Types with no concept: {checkResult.TypesWithNoConcept}. Findings: {checkResult.Diagnostics.Count}.";

    private bool IsWarningAsError(Diagnostic diagnostic)
    {
        return reportOptions.WarningsAsErrors && diagnostic.Severity == DiagnosticSeverity.Warning;
    }

    private Diagnostic Error(Diagnostic diagnostic)
    {
        return Diagnostic.Create(diagnostic.Id, diagnostic.Descriptor.Category, diagnostic.GetMessage(), DiagnosticSeverity.Error, diagnostic.DefaultSeverity, isEnabledByDefault: true, warningLevel: 0, location: diagnostic.Location);
    }
}
