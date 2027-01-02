using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Filters;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record ExceptGenericArgumentOfSelector(ConnectionKind ConnectionKind, Type Type, FilterTrait? Trait): Selector
{
    private GenericArgumentOf GenericArgumentOf => new(ConnectionKind, Type, Trait, null);

    protected override bool Check(TypeContext type, TypeContext subject)
    {
        return !GenericArgumentOf.Matches(type);
    }

    private protected override IEnumerable<ITypeFilter> OwnFilters()
    {
        return [GenericArgumentOf];
    }
}
