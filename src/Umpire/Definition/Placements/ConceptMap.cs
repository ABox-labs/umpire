using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Placements;

internal sealed class ConceptMap(IReadOnlyList<INamedTypeSymbol> namedTypeSymbols, Dictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts)
{
    public Place? PlaceOf(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol outer = namedTypeSymbol;
        while(outer.ContainingType is not null)
        {
            outer = outer.ContainingType;
        }
        return places.GetValueOrDefault(outer.OriginalDefinition);
    }

    public Type? ConceptOf(INamedTypeSymbol namedTypeSymbol)
    {
        return PlaceOf(namedTypeSymbol)?.Placement.Concept!.GetType();
    }

    public IEnumerable<INamedTypeSymbol> Types()
    {
        return namedTypeSymbols.Where(namedTypeSymbol => PlaceOf(namedTypeSymbol) is not null);
    }

    public IReadOnlyList<PlaceContext> PlaceContexts()
    {
        return placeContexts;
    }
}
