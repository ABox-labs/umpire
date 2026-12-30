using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record ExceptSelector(Type Type, Trait<TypeContext>? Trait): Selector(Type, Trait)
{
    protected override string Phrase => $"except {Excluded.Text}";

    private OfConceptSelector Excluded => new(Type, Trait);

    private protected override bool Check(TypeContext type, TypeContext subject)
    {
        return !Excluded.Selects(type, subject);
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return Excluded.Traits();
    }
}
