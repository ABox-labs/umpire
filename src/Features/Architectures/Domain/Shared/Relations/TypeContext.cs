using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Architectures.Relations;

public sealed record TypeContext: IRuleContext
{
    internal TypeContext(INamedTypeSymbol namedTypeSymbol, Place place, ConceptMap conceptMap, IServiceProvider models)
    {
        NamedTypeSymbol = namedTypeSymbol;
        Place = place;
        ConceptMap = conceptMap;
        Models = models;
    }

    public INamedTypeSymbol NamedTypeSymbol
    {
        get;
    }

    public Place Place
    {
        get;
    }

    public Compilation Compilation => Models.GetRequiredService<Solution>().Compilation(NamedTypeSymbol)!;

    public Location Location => NamedTypeSymbol.SourceLocation();

    public string ConceptName => Place.Concept?.Name ?? (Models.GetRequiredService<Solution>().Compilation(NamedTypeSymbol) is null ? "Package" : "Unplaced");

    public string Name => NamedTypeSymbol.Name;

    internal IServiceProvider Models
    {
        get;
    }

    string IRuleContext.Description => $"type '{Name}'";

    string IRuleContext.FixTarget => $"'{Name}'";

    public ConceptMap ConceptMap
    {
        get;
    }

    internal TypeReach Reach => new(Place.Placement.Reach, Place.Placement.Resolving(NamedTypeSymbol));

    public TModel Get<TModel>() where TModel : class
    {
        return Models.GetRequiredService<Model<TModel>>().Value;
    }

    internal bool IsInRoot => ConceptMap.IsInRoot(NamedTypeSymbol);

    internal Place? PlaceOf(Type concept)
    {
        return Place.Path().FirstOrDefault(place => place.Placement.Holds(concept, NamedTypeSymbol))
            ?? (Place.Placement.Selects(concept, false, NamedTypeSymbol) ? ConceptMap.Root : null);
    }

    internal IEnumerable<TypeRelation> Relations()
    {
        return Get<TypeUses>().ByOwner[NamedTypeSymbol].Select(typeUse => new TypeRelation(this, Other(typeUse.Type), typeUse.Locations, typeUse.IsExposed, typeUse.IsInherited));
    }

    internal TypeContext Other(INamedTypeSymbol namedTypeSymbol)
    {
        return new TypeContext(namedTypeSymbol, ConceptMap.PlaceOf(namedTypeSymbol), ConceptMap, Models);
    }

    internal PlaceContext With(IEnumerable<TypeContext> types)
    {
        return new PlaceContext(Place, Location, [Place.Name], types.Select(type => type.NamedTypeSymbol).ToArray(), [], Models);
    }

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Reach.Replaces(near, far);
    }
}
