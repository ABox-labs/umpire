using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

public sealed record ExceptGenericArgumentOf(Type Type, Trait<TypeContext>? Trait): Selector(Type, Trait)
{
    protected override string Phrase => $"except generic argument of {Type.Title()}";

    private GenericArgumentOf GenericArgumentOf => new(Type, null);

    private protected override bool Check(TypeContext type, TypeContext subject)
    {
        return !GenericArgumentOf.Matches(type) || Trait?.Matches(type) == false;
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return base.OwnTraits().Prepend(GenericArgumentOf);
    }
}
