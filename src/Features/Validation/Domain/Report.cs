using System.Text.Json.Serialization;
using ABox.Umpire.Plugins.Settings;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

public sealed class Report
{
    internal Report(ValidationResult validationResult, ReportOptions reportOptions)
    {
        Diagnostics = validationResult.Diagnostics.Select(diagnostic => reportOptions.WarningsAsErrors && diagnostic.Severity == DiagnosticSeverity.Warning ? Error(diagnostic) : diagnostic).ToArray();
        ExitCode = Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) ? 1 : 0;
        Summary = $"Types checked: {validationResult.TypesChecked}. Types with no concept: {validationResult.TypesWithNoConcept}. Findings: {validationResult.Diagnostics.Count}.";
    }

    internal Report(SettingsException settingsException)
    {
        Diagnostics = [];
        ExitCode = 2;
        Summary = settingsException.Message;
    }

    [JsonIgnore]
    public IReadOnlyList<Diagnostic> Diagnostics { get; }

    public IReadOnlyList<string> Findings => Diagnostics.Select(diagnostic => diagnostic.ToString()).ToArray();

    public int ExitCode { get; }

    public string Summary { get; }

    private Diagnostic Error(Diagnostic diagnostic)
    {
        return Diagnostic.Create(diagnostic.Id, diagnostic.Descriptor.Category, diagnostic.GetMessage(), DiagnosticSeverity.Error, diagnostic.DefaultSeverity, isEnabledByDefault: true, warningLevel: 0, location: diagnostic.Location);
    }
}
