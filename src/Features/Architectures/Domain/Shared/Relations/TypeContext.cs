using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public sealed record TypeContext: IRuleContext
{
    internal TypeContext(INamedTypeSymbol namedTypeSymbol, Place place, ConceptMap conceptMap, AppModel appModel)
    {
        NamedTypeSymbol = namedTypeSymbol;
        Place = place;
        ConceptMap = conceptMap;
        AppModel = appModel;
    }

    public INamedTypeSymbol NamedTypeSymbol
    {
        get;
    }

    public Place Place
    {
        get;
    }

    public Compilation Compilation => AppModel.Solution.Compilation(NamedTypeSymbol)!;

    public Location Location => NamedTypeSymbol.SourceLocation();

    public string ConceptName => Place.Concept?.Name ?? (AppModel.Solution.Compilation(NamedTypeSymbol) is null ? "Package" : "Unplaced");

    public string Name => NamedTypeSymbol.Name;

    internal AppModel AppModel
    {
        get;
    }

    public ConceptMap ConceptMap
    {
        get;
    }

    internal Type? Asked
    {
        get; init;
    }

    internal TypeReach Reach => new(Place.Placement.Reach, Place.Placement.Resolving(NamedTypeSymbol));

    public TModel Get<TModel>() where TModel : class, IRuleModel
    {
        return AppModel.Get<TModel>();
    }

    internal bool IsInRoot => ConceptMap.IsInRoot(NamedTypeSymbol);

    internal Place? PlaceOf(Type concept)
    {
        return Place.Path().FirstOrDefault(place => place.Placement.Holds(concept, NamedTypeSymbol))
            ?? (Place.Placement.Selects(concept, false, NamedTypeSymbol) ? ConceptMap.Root : null);
    }

    internal IEnumerable<TypeRelation> Relations()
    {
        return Get<TypeUses>().ByOwner[NamedTypeSymbol].Select(typeUse => new TypeRelation(this, TypeOf(typeUse.Type), typeUse.Locations, typeUse.Traits));
    }

    public TypeContext TypeOf(INamedTypeSymbol namedTypeSymbol)
    {
        return new TypeContext(namedTypeSymbol, ConceptMap.PlaceOf(namedTypeSymbol), ConceptMap, AppModel);
    }

    string IRuleContext.Title => $"{ConceptName} type '{Name}'";

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Reach.Replaces(near, far);
    }
}
