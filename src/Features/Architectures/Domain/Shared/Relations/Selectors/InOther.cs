using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record InOther(Type Type, Trait<TypeContext>? Trait): TargetSelector(Type, Trait)
{
    protected override string Phrase => $"in other {Type.Name}";

    protected override bool Matches(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return places.Any(place => place.Of(Type) is Place to && subject.Place.Of(Type) is Place from && to.Address != from.Address);
    }
}
