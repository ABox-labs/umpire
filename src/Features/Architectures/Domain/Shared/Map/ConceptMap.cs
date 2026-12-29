using ABox.Umpire.Architectures.Generics;
using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Map;

public sealed class ConceptMap
{
    private readonly IReadOnlyDictionary<INamedTypeSymbol, Place> places;
    private readonly SourceTypes sourceTypes;
    private readonly Dictionary<INamedTypeSymbol, TypeReach> reaches = new(SymbolEqualityComparer.Default);

    internal ConceptMap(Place root, IReadOnlyDictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts, SourceTypes sourceTypes, GenericArguments genericArguments, int typesWithNoConcept)
    {
        Root = root;
        this.places = places;
        PlaceContexts = placeContexts;
        this.sourceTypes = sourceTypes;
        GenericArguments = genericArguments;
        TypesWithNoConcept = typesWithNoConcept;
        Types = places.Keys.ToArray();
    }

    public IReadOnlyList<INamedTypeSymbol> Types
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

    internal GenericArguments GenericArguments
    {
        get;
    }

    internal int TypesWithNoConcept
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

    internal TypeReach Reach(INamedTypeSymbol namedTypeSymbol, Place place)
    {
        if(!reaches.TryGetValue(namedTypeSymbol, out TypeReach? reach))
        {
            reach = new TypeReach(place.Placement.Reach, place.Path().SelectMany(outer => outer.Placement.Resolving(namedTypeSymbol)));
            reaches.Add(namedTypeSymbol, reach);
        }
        return reach;
    }

    public INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        return sourceTypes.Source(namedTypeSymbol);
    }

    internal Compilation? Compilation(INamedTypeSymbol namedTypeSymbol)
    {
        return sourceTypes.Compilation(namedTypeSymbol);
    }
}
