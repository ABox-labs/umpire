using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Under(Type Concept, IReadOnlyList<Trait<TypeContext>> Traits): ConceptSelector(Concept, Traits)
{
    protected override string Phrase => $"under {Concept.Name}";

    protected override bool Matches(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return places.Any(place => place.Of(Concept) is not null);
    }
}
