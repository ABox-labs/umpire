using Microsoft.CodeAnalysis;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public sealed class Selector
{
    private readonly List<Type> concepts;

    internal Selector(Type concept)
    {
        concepts = [concept];
    }

    public IReadOnlyList<Type> Concepts => concepts;

    public Type? Under
    {
        get; private set;
    }

    public string Text => string.Join(" or ", concepts.Select(concept => concept.Name)) + (Under is null ? "" : $" under {Under.Name}");

    internal void Add(Type concept)
    {
        concepts.Add(concept);
    }

    internal void Narrow(Type under)
    {
        Under = under;
    }

    internal IEnumerable<INamedTypeSymbol> Types(ConceptMap conceptMap)
    {
        return conceptMap.Types().Where(namedTypeSymbol => Matches(namedTypeSymbol, conceptMap));
    }

    internal IEnumerable<INamedTypeSymbol> Contained(ConceptMap conceptMap)
    {
        return conceptMap.Types().Where(namedTypeSymbol => Contains(namedTypeSymbol, conceptMap));
    }

    internal bool Contains(INamedTypeSymbol namedTypeSymbol, ConceptMap conceptMap)
    {
        Place? place = conceptMap.PlaceOf(namedTypeSymbol);
        return place is not null
            && concepts.Any(concept => place.Of(concept) is not null)
            && (Under is null || place.Of(Under) is not null);
    }

    internal bool Matches(INamedTypeSymbol namedTypeSymbol, ConceptMap conceptMap)
    {
        Place? place = conceptMap.PlaceOf(namedTypeSymbol);
        return place is not null
            && concepts.Contains(place.Placement.Concept!.GetType())
            && (Under is null || place.Of(Under) is not null);
    }
}
