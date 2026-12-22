using Microsoft.CodeAnalysis;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

public sealed class Selector
{
    private readonly List<Type> concepts;
    private Type? under;

    internal Selector(Type concept)
    {
        concepts = [concept];
    }

    internal string Text => string.Join(" or ", concepts.Select(concept => concept.Name)) + (under is null ? "" : $" under {under.Name}");

    internal void Add(Type concept)
    {
        concepts.Add(concept);
    }

    internal void Narrow(Type concept)
    {
        under = concept;
    }

    internal bool Contains(INamedTypeSymbol namedTypeSymbol, ConceptMap conceptMap)
    {
        return Fits(namedTypeSymbol, conceptMap, place => concepts.Any(concept => place.Of(concept) is not null));
    }

    internal bool Matches(INamedTypeSymbol namedTypeSymbol, ConceptMap conceptMap)
    {
        return Fits(namedTypeSymbol, conceptMap, place => concepts.Contains(place.Placement.Concept!.GetType()));
    }

    private bool Fits(INamedTypeSymbol namedTypeSymbol, ConceptMap conceptMap, Func<Place, bool> concept)
    {
        Place? place = conceptMap.PlaceOf(namedTypeSymbol);
        return place is not null && concept(place) && (under is null || place.Of(under) is not null);
    }
}
