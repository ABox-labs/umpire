using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Placements.Traits;

public sealed record Required: PlacementTrait
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP006",
        "Required place is empty",
        "{0} place '{1}' has no {0}, and {0} is Required. Fix: add a {0} to '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(PlaceContext context)
    {
        return context.Count > 0;
    }

    public override Diagnostic Misfit(PlaceContext context)
    {
        return Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Address);
    }
}
