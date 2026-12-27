using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record Member(Type Type, bool IsOwn): Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return (IsOwn ? context.NamedTypeSymbol.HasName(Type) : context.NamedTypeSymbol.Is(Type)) || context.Place.Path().Any(place => place.Placement.Resolves(Type, context.NamedTypeSymbol));
    }
}
