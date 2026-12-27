using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record OfConcept(Type Concept, IReadOnlyList<Trait<TypeContext>> Traits): ConceptSelector(Concept, Traits)
{
    private readonly Member member = new(Concept);

    protected override string Phrase => Concept.Name;

    internal override IEnumerable<Trait<TypeContext>> AllTraits => Traits.Prepend(member);

    protected override bool Matches(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return places.Any(place => place.Concept == Concept) || member.Matches(type);
    }
}
