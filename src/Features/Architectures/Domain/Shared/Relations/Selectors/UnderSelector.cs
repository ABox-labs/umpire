using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record UnderSelector(Type Type, FilterTrait? Trait): PlaceSelector(Type, Trait)
{
    protected override string Phrase => $"under {Type.Name}";

    private OfConceptSelector Outer => new(Type, null);

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return Outer.Selects(type, subject);
    }

    private protected override bool? Holds(Place place)
    {
        return Outer.Reaches(place);
    }
}
