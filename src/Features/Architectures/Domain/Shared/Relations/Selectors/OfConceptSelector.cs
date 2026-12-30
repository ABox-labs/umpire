using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal record OfConceptSelector(Type Type, Trait<TypeContext>? Trait): ConceptSelector(Type, Trait)
{
    protected override string Phrase => Type.Title();

    private protected Member Member => new(Type, IsOwn);

    private bool IsOwn => Trait?.Includes<OwnType<TypeContext>>() == true;

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return IsOwn ? type.Place.Concept == Type || Member.Matches(type) : Contains(type);
    }

    private protected virtual bool Contains(TypeContext type)
    {
        return type.Place.Of(Type) is not null || Member.Matches(type);
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return base.OwnTraits().Prepend(Member);
    }
}
