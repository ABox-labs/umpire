using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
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

    public AppModel AppModel
    {
        get;
    }

    string IRuleContext.Description => $"type '{Name}'";

    string IRuleContext.FixTarget => $"'{Name}'";

    public ConceptMap ConceptMap
    {
        get;
    }

    internal TypeReach Reach => new(Place.Placement.Reach, Place.Path().SelectMany(outer => outer.Placement.Resolving(NamedTypeSymbol)));

    internal IEnumerable<TypeRelation> Relations()
    {
        return AppModel.Get(new TypeUsesQuery()).ByOwner[NamedTypeSymbol].Select(typeUse => new TypeRelation(this, Other(typeUse.Type), typeUse.Locations, typeUse.IsExposed, typeUse.IsInherited));
    }

    internal TypeContext Other(INamedTypeSymbol namedTypeSymbol)
    {
        return new TypeContext(namedTypeSymbol, ConceptMap.Of(namedTypeSymbol) ?? ConceptMap.Root, ConceptMap, AppModel);
    }

    internal PlaceContext With(IEnumerable<TypeContext> types)
    {
        return new PlaceContext(Place, Location, [Place.Name], types.Select(type => type.NamedTypeSymbol).ToArray(), [], AppModel);
    }

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Reach.Replaces(near, far);
    }
}
