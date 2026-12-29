using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations;

public sealed record TypeContext: IRuleContext
{
    internal TypeContext(INamedTypeSymbol namedTypeSymbol, Place place, ConceptMap conceptMap)
    {
        NamedTypeSymbol = namedTypeSymbol;
        Place = place;
        ConceptMap = conceptMap;
    }

    public INamedTypeSymbol NamedTypeSymbol
    {
        get;
    }

    public Place Place
    {
        get;
    }

    public Compilation Compilation => AppModel.Compilation(NamedTypeSymbol)!;

    public Location Location => NamedTypeSymbol.SourceLocation();

    public string ConceptName => Place.Concept?.Name ?? (AppModel.Compilation(NamedTypeSymbol) is null ? "Package" : "Unplaced");

    public string Name => NamedTypeSymbol.Name;

    public AppModel AppModel => ConceptMap.AppModel;

    string IRuleContext.Description => $"type '{Name}'";

    string IRuleContext.FixTarget => $"'{Name}'";

    public ConceptMap ConceptMap
    {
        get;
    }

    internal TypeReach Reach => ConceptMap.Reach(NamedTypeSymbol, Place);

    internal IEnumerable<TypeRelation> Relations()
    {
        return AppModel.TypeUses.From(NamedTypeSymbol).Select(typeUse => new TypeRelation(this, Other(typeUse.Type), typeUse.Location, typeUse.IsExposed, typeUse.IsInherited));
    }

    internal TypeContext Other(INamedTypeSymbol namedTypeSymbol)
    {
        return new TypeContext(namedTypeSymbol, ConceptMap.Of(namedTypeSymbol) ?? ConceptMap.Root, ConceptMap);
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
