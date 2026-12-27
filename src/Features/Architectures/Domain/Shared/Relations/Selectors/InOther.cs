using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record InOther(Type Concept, IReadOnlyList<Trait<TypeContext>> Traits): TargetSelector(Concept, Traits)
{
    protected override string Phrase => $"in other {Concept.Name}";

    protected override bool Matches(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return places.Any(place => place.Of(Concept) is Place to && subject.Place.Of(Concept) is Place from && to.Address != from.Address);
    }
}
