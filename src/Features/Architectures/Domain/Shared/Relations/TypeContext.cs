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

    public Compilation Compilation => ConceptMap.Compilation(NamedTypeSymbol)!;

    public Location Location => NamedTypeSymbol.SourceLocation();

    public string ConceptName => Place.Concept?.Name ?? (ConceptMap.Compilation(NamedTypeSymbol) is null ? "Package" : "Unplaced");

    public string Name => NamedTypeSymbol.Name;

    string IRuleContext.Description => $"type '{Name}'";

    string IRuleContext.FixTarget => $"'{Name}'";

    public ConceptMap ConceptMap
    {
        get;
    }

    internal TypeReach Reach => ConceptMap.Reach(NamedTypeSymbol, Place);

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Reach.Replaces(near, far);
    }
}
