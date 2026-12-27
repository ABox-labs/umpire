using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record Member(Type Type): Trait<TypeContext>
{
    public override bool Matches(TypeContext context)
    {
        return context.NamedTypeSymbol.Is(Type) || context.Place.Path().Any(place => place.Placement.Resolves(Type, context.NamedTypeSymbol));
    }
}
