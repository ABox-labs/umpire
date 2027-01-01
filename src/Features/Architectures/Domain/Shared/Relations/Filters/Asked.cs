namespace ABox.Umpire.Architectures.Relations.Filters;

internal sealed record Asked(Type Type, FilterTrait Trait): ITypeFilter
{
    public bool Matches(TypeContext context)
    {
        return Trait.Matches(context with { Asked = Type });
    }
}
