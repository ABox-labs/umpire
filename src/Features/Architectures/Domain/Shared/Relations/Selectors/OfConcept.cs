using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record OfConcept(Type Concept, IReadOnlyList<Trait<TypeContext>> Traits): ConceptSelector(Concept, Traits)
{
    protected override string Phrase => Concept.Name;

    protected override bool Matches(IReadOnlyList<Place> places, TypeContext subject)
    {
        return places.Any(place => place.Concept == Concept);
    }
}
