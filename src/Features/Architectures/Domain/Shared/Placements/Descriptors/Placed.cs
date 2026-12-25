using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Conditions;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Descriptors;

internal sealed record Placed(): Descriptor<PlaceContext>(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP015",
        "Unplaced type",
        "Type '{0}' is not in a place, and the default for unplaced types is Denied. Fix: move '{0}' to a place, add a place for its folder, or make the place around it Open.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(PlaceContext context)
    {
        return HasRule(context.Placement.Condition) || context.Strangers.Count == 0;
    }

    public override IEnumerable<Diagnostic> Findings(PlaceContext context)
    {
        return Fits(context) ? [] : context.Strangers.Select(namedTypeSymbol => Diagnostic.Create(diagnosticDescriptor, namedTypeSymbol.Locations[0], namedTypeSymbol.Name));
    }

    private bool HasRule(Condition<PlaceContext>? condition)
    {
        return condition is not null && condition.Parts().Any(part => part is Exclusive or Open);
    }
}
