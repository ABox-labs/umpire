
namespace ABox.Umpire.Architectures.Relations.Filters;

internal sealed record Member(Type Type): ITypeFilter
{
    public bool Matches(TypeContext context)
    {
        return context.Place.Placement.Selects(Type, false, context.NamedTypeSymbol);
    }
}
