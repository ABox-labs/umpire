using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Map;

public sealed class ConceptMap
{
    private readonly IReadOnlyDictionary<INamedTypeSymbol, Place> places;

    internal ConceptMap(Place root, IReadOnlyDictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts, IReadOnlyList<INamedTypeSymbol> unplacedTypes)
    {
        Root = root;
        this.places = places;
        PlaceContexts = placeContexts;
        PlacedTypes = places.Keys.ToArray();
        UnplacedTypes = unplacedTypes;
    }

    public IReadOnlyList<INamedTypeSymbol> PlacedTypes
    {
        get;
    }

    public IReadOnlyList<INamedTypeSymbol> UnplacedTypes
    {
        get;
    }

    internal Place Root
    {
        get;
    }

    internal IReadOnlyList<PlaceContext> PlaceContexts
    {
        get;
    }

    public Place? Of(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol outer = namedTypeSymbol;
        while(outer.ContainingType is not null)
        {
            outer = outer.ContainingType;
        }
        return places.GetValueOrDefault(outer);
    }
}
