using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations;

internal sealed record NotTrait(Trait Trait): Trait
{
    internal override object Topic => IsJoined ? this : Trait.Topic;

    protected override string Phrase => $"not {Trait}";

    internal override bool? Includes(Place place, Type asked)
    {
        return !Trait.Reaches(place, asked);
    }

    protected override bool Check(TypeContext context)
    {
        return !Trait.Matches(context);
    }
}
