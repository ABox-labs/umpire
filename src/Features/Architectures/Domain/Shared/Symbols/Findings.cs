using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Symbols;

internal static class Findings
{
    public static Diagnostic Create(Type rule, Location location, string message)
    {
        DiagnosticDescriptor diagnosticDescriptor = new(rule.Word(), English.Capitalize(English.Split(rule.Word())), "{0}", "Architecture", DiagnosticSeverity.Error, isEnabledByDefault: true);
        return Diagnostic.Create(diagnosticDescriptor, location, message);
    }
}
