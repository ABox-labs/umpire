using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal record OfConceptSelector(Type Type, FilterTrait? Trait): MemberSelector(Type, Trait)
{
    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.Place.Of(Type) is not null || base.Matches(type, subject);
    }

    private protected override bool? Holds(Place place)
    {
        return Type.IsSubclassOf(typeof(Concept)) && !Type.IsAssignableTo(typeof(IConceptResolver)) ? place.Of(Type) is not null : null;
    }
}
