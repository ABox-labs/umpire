using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules.Traits;

public sealed record Abstract(): RuleTrait(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP012",
        "Type is not abstract",
        "{0} type '{1}' is not abstract, and {0} is Abstract. Fix: add 'abstract' to '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(TypeContext context)
    {
        return context.NamedTypeSymbol.IsAbstract;
    }
}
