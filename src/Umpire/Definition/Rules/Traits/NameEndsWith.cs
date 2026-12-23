using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Rules.Traits;

public sealed record NameEndsWith(string Suffix): RuleTrait(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP002",
        "Wrong name",
        "{0} type '{1}' has a name that does not end with '{2}'. Fix: rename '{1}' to end with '{2}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(TypeContext context)
    {
        return context.Name.EndsWith(Suffix, StringComparison.Ordinal);
    }

    public override IReadOnlyList<object> Details(TypeContext context)
    {
        return [Suffix];
    }
}
