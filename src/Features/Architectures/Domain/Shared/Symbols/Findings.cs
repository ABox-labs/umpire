using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Symbols;

internal static class Findings
{
    public const string Statement = "Statement";

    public static Diagnostic Create(Type rule, Location location, string message, object? statement = null)
    {
        DiagnosticDescriptor diagnosticDescriptor = new(rule.Word(), English.Capitalize(English.Split(rule.Word())), "{0}", "Architecture", DiagnosticSeverity.Error, isEnabledByDefault: true);
        return Diagnostic.Create(diagnosticDescriptor, location, ImmutableDictionary<string, string?>.Empty.Add(Statement, statement?.ToString()), message);
    }
}
