namespace ABox.Umpire.Architectures.Relations.Filters;

internal sealed record Asked(Type Type, Trait Trait): ITypeFilter
{
    public bool Matches(TypeContext context)
    {
        return Trait.Matches(context with { Asked = Type });
    }
}
