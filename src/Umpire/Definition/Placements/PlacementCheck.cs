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

    public IEnumerable<Diagnostic> Check(Placement placement)
    {
        foreach(Placement child in placement.Children)
        {
            foreach(PlaceContext placeContext in conceptMap.PlacesOf(child))
            {
                foreach(Diagnostic diagnostic in Traits(child, placeContext).Concat(Names(child, placeContext)))
                {
                    yield return diagnostic;
                }
            }
            foreach(Diagnostic diagnostic in Check(child))
            {
                yield return diagnostic;
            }
        }
    }

    private IEnumerable<Diagnostic> Traits(Placement placement, PlaceContext placeContext)
    {
        IEnumerable<Trait<PlaceContext>> misfits = placement.Trait?.Misfits(placeContext) ?? [];
        return misfits.Select(misfit => misfit is PlacementTrait placementTrait
            ? placementTrait.Misfit(placeContext)
            : Diagnostic.Create(traitDescriptor, placeContext.Location, placeContext.Concept, placeContext.Address, misfit.Text));
    }

    private IEnumerable<Diagnostic> Names(Placement placement, PlaceContext placeContext)
    {
        string? suffix = placement.Concept!.Options().NameEndsWith;
        return suffix is null
            ? []
            : placeContext.Types
                .Where(namedTypeSymbol => !namedTypeSymbol.Name.EndsWith(suffix, StringComparison.Ordinal))
                .Select(namedTypeSymbol => Diagnostic.Create(nameDescriptor, namedTypeSymbol.Locations[0], placeContext.Concept, namedTypeSymbol.Name, suffix));
    }
}
