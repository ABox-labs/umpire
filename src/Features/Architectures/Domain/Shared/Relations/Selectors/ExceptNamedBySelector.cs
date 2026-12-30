using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record ExceptNamedBySelector(ConnectionKind ConnectionKind, Type Type, Trait<TypeContext>? Trait): ConnectionSelector(ConnectionKind, Type, Trait)
{
    protected override string Phrase => $"except {ConnectionKind.Name} of {Type.Title()}";

    private NamedBy NamedBy => new(ConnectionKind, Type, null);

    private protected override bool Check(TypeContext type, TypeContext subject)
    {
        return !NamedBy.Matches(type) || Trait?.Matches(type) == false;
    }

    private protected override IEnumerable<Trait<TypeContext>> OwnTraits()
    {
        return Trait is null ? [NamedBy] : [NamedBy, Trait];
    }
}
