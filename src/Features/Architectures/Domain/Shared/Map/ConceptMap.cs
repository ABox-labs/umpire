using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Map;

public sealed class ConceptMap
{
    private readonly IReadOnlyDictionary<INamedTypeSymbol, Place> places;
    private readonly HashSet<INamedTypeSymbol> inRoot;

    internal ConceptMap(Place root, IReadOnlyDictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts, IReadOnlyList<INamedTypeSymbol> typesInRoot, IReadOnlyList<INamedTypeSymbol> unplacedTypes)
    {
        Root = root;
        this.places = places;
        PlaceContexts = placeContexts;
        PlacedTypes = places.Keys.ToArray();
        TypesInRoot = typesInRoot;
        inRoot = new HashSet<INamedTypeSymbol>(typesInRoot, SymbolEqualityComparer.Default);
        UnplacedTypes = unplacedTypes;
    }

    public IReadOnlyList<INamedTypeSymbol> PlacedTypes
    {
        get;
    }

    public IReadOnlyList<INamedTypeSymbol> TypesInRoot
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

    internal Place PlaceOf(INamedTypeSymbol namedTypeSymbol)
    {
        return Of(namedTypeSymbol) ?? Root;
    }

    internal bool IsInRoot(INamedTypeSymbol namedTypeSymbol)
    {
        return inRoot.Contains(Outer(namedTypeSymbol));
    }

    public Place? Of(INamedTypeSymbol namedTypeSymbol)
    {
        return places.GetValueOrDefault(Outer(namedTypeSymbol));
    }

    private static INamedTypeSymbol Outer(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.ContainingType is INamedTypeSymbol outer ? Outer(outer) : namedTypeSymbol;
    }
}
