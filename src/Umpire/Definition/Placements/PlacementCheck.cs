using Microsoft.CodeAnalysis;
using Umpire.Definition.Placements.Traits;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Placements;

internal sealed class PlacementCheck(ConceptMap conceptMap)
{
    private static readonly DiagnosticDescriptor traitDescriptor = new(
        "UMP003",
        "Place does not fit its traits",
        "{0} place '{1}' does not fit {2}. Fix: change '{1}' to fit {2}.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor nameDescriptor = new(
        "UMP002",
        "Wrong name",
        "{0} type '{1}' has a name that does not end with '{2}'. Fix: rename '{1}' to end with '{2}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public IEnumerable<Diagnostic> Check()
    {
        return conceptMap.PlaceContexts().SelectMany(placeContext => Traits(placeContext).Concat(Names(placeContext)));
    }

    private IEnumerable<Diagnostic> Traits(PlaceContext placeContext)
    {
        IEnumerable<Trait<PlaceContext>> misfits = placeContext.Placement.Trait?.Misfits(placeContext) ?? [];
        return misfits.Select(misfit => misfit is PlacementTrait placementTrait
            ? placementTrait.Misfit(placeContext)
            : Diagnostic.Create(traitDescriptor, placeContext.Location, placeContext.ConceptName, placeContext.Address, misfit.Text));
    }

    private IEnumerable<Diagnostic> Names(PlaceContext placeContext)
    {
        string? suffix = placeContext.Placement.Concept!.Options().NameEndsWith;
        return suffix is null
            ? []
            : placeContext.Types
                .Where(namedTypeSymbol => !namedTypeSymbol.Name.EndsWith(suffix, StringComparison.Ordinal))
                .Select(namedTypeSymbol => Diagnostic.Create(nameDescriptor, namedTypeSymbol.Locations[0], placeContext.ConceptName, namedTypeSymbol.Name, suffix));
    }
}
