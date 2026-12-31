using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record ExceptNamedBySelector(ConnectionKind ConnectionKind, Type Type, Trait? Trait): Selector
{
    protected override string Phrase => $"except {ConnectionKind.Name} of {Type.Title()}";

    private NamedBy NamedBy => new(ConnectionKind, Type, null);

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return !NamedBy.Matches(type) || Trait?.Matches(type) == false;
    }

    private protected override IEnumerable<Trait> OwnTraits()
    {
        return Trait is null ? [NamedBy] : [NamedBy, Trait];
    }
}
