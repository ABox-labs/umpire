using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record Member(Type Type, bool IsOwn): Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return context.Place.Placement.Selects(Type, IsOwn, context.NamedTypeSymbol);
    }
}
