using ABox.Umpire.Definition.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Placements;

internal sealed class ConceptMap(Dictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts, IReadOnlyList<INamedTypeSymbol> typesWithNoConcept)
{
    public IReadOnlyList<TypeContext> TypeContexts { get; } = places.Select(place => new TypeContext(place.Key, place.Value)).ToArray();

    public IReadOnlyList<PlaceContext> PlaceContexts { get; } = placeContexts;

    public IReadOnlyList<INamedTypeSymbol> TypesWithNoConcept { get; } = typesWithNoConcept;

    public TypeContext? Of(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol outer = namedTypeSymbol;
        while(outer.ContainingType is not null)
        {
            outer = outer.ContainingType;
        }
        return places.TryGetValue(outer, out Place? place) ? new TypeContext(namedTypeSymbol, place) : null;
    }
}
