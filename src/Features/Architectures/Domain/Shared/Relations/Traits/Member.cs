
namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record Member(Type Type): Trait
{
    protected override bool Check(TypeContext context)
    {
        return context.Place.Placement.Selects(Type, false, context.NamedTypeSymbol);
    }
}
