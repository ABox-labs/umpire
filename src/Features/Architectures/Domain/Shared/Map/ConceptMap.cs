using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Map;

public sealed class ConceptMap
{
    private readonly IReadOnlyDictionary<INamedTypeSymbol, Place> places;
    private readonly Dictionary<INamedTypeSymbol, TypeReach> reaches = new(SymbolEqualityComparer.Default);

    internal ConceptMap(Place root, IReadOnlyDictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts, AppModel appModel, int typesWithNoConcept)
    {
        Root = root;
        this.places = places;
        PlaceContexts = placeContexts;
        AppModel = appModel;
        TypesWithNoConcept = typesWithNoConcept;
        Types = places.Keys.ToArray();
    }

    public IReadOnlyList<INamedTypeSymbol> Types
    {
        get;
    }

    internal AppModel AppModel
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
        return AppModel.SourceTypes.Source(namedTypeSymbol);
    }

    internal Compilation? Compilation(INamedTypeSymbol namedTypeSymbol)
    {
        return AppModel.SourceTypes.Compilation(namedTypeSymbol);
    }
}
