using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations.Selectors;

internal sealed record ExceptGenericArgumentOfSelector(ConnectionKind ConnectionKind, Type Type, FilterTrait? Trait): Selector
{
    protected override string Phrase => $"except {ConnectionKind.Name} of {Type.Title()}";

    protected override string Words => $"except {English.WithArticle(ConnectionKind.Name)} of {new OfConceptSelector(Type, Trait).Describe("type")}";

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
