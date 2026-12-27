using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record OfConcept(Type Type, Trait<TypeContext>? Trait): ConceptSelector(Type, Trait)
{
    protected override string Phrase => Type.Name;

    private Member Member => new(Type);

    protected override bool Matches(TypeContext type, TypeContext subject)
    {
        return type.Place.Of(Type) is not null || Member.Matches(type);
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return base.OwnTraits().Prepend(Member);
    }
}
