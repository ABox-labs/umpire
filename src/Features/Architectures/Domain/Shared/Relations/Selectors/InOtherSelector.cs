using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record InOtherSelector(Type Type, FilterTrait? Trait): TargetSelector(Type, Trait)
{
    protected override string Words => $"in another {Type.Name}";

    protected override string Phrase => $"in other {Type.Name}";

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.PlaceOf(Type) is Place to && subject.PlaceOf(Type) is Place from && to.Name != from.Name;
    }
}
