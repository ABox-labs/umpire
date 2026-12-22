using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Placements;

internal sealed class ConceptMap(Dictionary<INamedTypeSymbol, Placement> owners, Dictionary<Placement, List<PlaceContext>> placeContexts)
{
    public Type? ConceptOf(INamedTypeSymbol namedTypeSymbol)
    {
        return owners.GetValueOrDefault(namedTypeSymbol)?.Concept!.GetType();
    }

    public IEnumerable<INamedTypeSymbol> TypesOf(Type concept)
    {
        return owners.Where(pair => pair.Value.Concept!.GetType() == concept).Select(pair => pair.Key);
    }

    public IReadOnlyList<PlaceContext> PlacesOf(Placement placement)
    {
        return placeContexts[placement];
    }
}
