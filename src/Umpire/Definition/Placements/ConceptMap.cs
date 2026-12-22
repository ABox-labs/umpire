using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Placements;

internal sealed class ConceptMap(Dictionary<INamedTypeSymbol, Place> places, Dictionary<Placement, List<PlaceContext>> placeContexts)
{
    public Place? PlaceOf(INamedTypeSymbol namedTypeSymbol)
    {
        return places.GetValueOrDefault(namedTypeSymbol);
    }

    public Type? ConceptOf(INamedTypeSymbol namedTypeSymbol)
    {
        return PlaceOf(namedTypeSymbol)?.Placement.Concept!.GetType();
    }

    public IEnumerable<INamedTypeSymbol> Types()
    {
        return places.Keys;
    }

    public IEnumerable<INamedTypeSymbol> TypesOf(Type concept)
    {
        return Types().Where(namedTypeSymbol => ConceptOf(namedTypeSymbol) == concept);
    }

    public IReadOnlyList<PlaceContext> PlacesOf(Placement placement)
    {
        return placeContexts[placement];
    }
}
