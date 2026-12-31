using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record ExceptGenericArgumentOfSelector(ConnectionKind ConnectionKind, Type Type, FilterTrait? Trait): Selector
{
    protected override string Phrase => $"except {ConnectionKind.Name} of {Type.Title()}";

    private GenericArgumentOf GenericArgumentOf => new(ConnectionKind, Type, null);

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return !GenericArgumentOf.Matches(type) || Trait?.Matches(type) == false;
    }

    private protected override IEnumerable<ITypeFilter> OwnFilters()
    {
        return Trait is null ? [GenericArgumentOf] : [GenericArgumentOf, Trait];
    }
}
