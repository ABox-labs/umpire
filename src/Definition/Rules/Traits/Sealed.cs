using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules.Traits;

public sealed record Sealed(): RuleTrait(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP010",
        "Type is not sealed",
        "{0} type '{1}' is not sealed, and {0} is Sealed. Fix: add 'sealed' to '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(TypeContext context)
    {
        return context.NamedTypeSymbol.IsSealed;
    }
}
