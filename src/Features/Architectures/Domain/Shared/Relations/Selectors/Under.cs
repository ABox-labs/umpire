using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record Under(Type Type, Trait<TypeContext>? Trait): ConceptSelector(Type, Trait)
{
    protected override string Phrase => $"under {Type.Name}";

    protected override bool Matches(TypeContext type, IReadOnlyList<Place> places, TypeContext subject)
    {
        return places.Any(place => place.Of(Type) is not null);
    }
}
