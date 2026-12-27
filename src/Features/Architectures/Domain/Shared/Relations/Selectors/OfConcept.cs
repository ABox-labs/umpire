using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal record OfConcept(Type Type, Trait<TypeContext>? Trait): ConceptSelector(Type, Trait)
{
    protected override string Phrase => Type.Name;

    private Member Member => new(Type, IsOwn);

    private bool IsOwn => Trait?.Includes<OwnType<TypeContext>>() == true;

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return (IsOwn ? type.Place.Concept == Type : Contains(type.Place)) || Member.Matches(type);
    }

    private protected virtual bool Contains(Place place)
    {
        return place.Of(Type) is not null;
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return base.OwnTraits().Prepend(Member);
    }
}
