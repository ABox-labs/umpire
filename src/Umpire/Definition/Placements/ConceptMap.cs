using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;

namespace Umpire.Definition.Placements;

internal sealed class ConceptMap(IReadOnlyList<INamedTypeSymbol> namedTypeSymbols, Dictionary<TypeKey, Place> places, Dictionary<Placement, List<PlaceContext>> placeContexts)
{
    public Place? PlaceOf(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol outer = namedTypeSymbol;
        while(outer.ContainingType is not null)
        {
            outer = outer.ContainingType;
        }
        return places.GetValueOrDefault(new TypeKey(outer));
    }

    public Type? ConceptOf(INamedTypeSymbol namedTypeSymbol)
    {
        return PlaceOf(namedTypeSymbol)?.Placement.Concept!.GetType();
    }

    public IEnumerable<INamedTypeSymbol> Types()
    {
        return namedTypeSymbols.Where(namedTypeSymbol => PlaceOf(namedTypeSymbol) is not null);
    }

    public IEnumerable<INamedTypeSymbol> TypesOf(Type concept)
    {
        return Types().Where(namedTypeSymbol => ConceptOf(namedTypeSymbol) == concept);
    }

    public IEnumerable<PlaceContext> PlaceContexts()
    {
        return placeContexts.Values.SelectMany(contexts => contexts);
    }
}
