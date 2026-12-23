using ABox.Umpire.App.Features.Validation.Domain.Shared;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Tests;

public sealed class ReportTests
{
    [TestCase(false, DiagnosticSeverity.Warning, 0)]
    [TestCase(true, DiagnosticSeverity.Error, 1)]
    public void Warning_is_error_with_warnings_as_errors(bool warningsAsErrors, DiagnosticSeverity severity, int exitCode)
    {
        DiagnosticDescriptor diagnosticDescriptor = new("TEST001", "Title", "Message", "Tests", DiagnosticSeverity.Warning, isEnabledByDefault: true);
        ReportOptions reportOptions = new();
        reportOptions.WarningsAsErrors = warningsAsErrors;

        Report report = new(new CheckResult([Diagnostic.Create(diagnosticDescriptor, Location.None)], TypesChecked: 1, TypesWithNoConcept: 0), reportOptions);

        using(Assert.EnterMultipleScope())
        {
            Assert.That(report.Diagnostics.Single().Severity, Is.EqualTo(severity));
            Assert.That(report.ExitCode, Is.EqualTo(exitCode));
        }
    }
}
