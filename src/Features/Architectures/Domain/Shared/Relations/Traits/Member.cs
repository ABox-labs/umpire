using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record Member(Type Type, bool IsOwn): Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return IsOwn
            ? context.NamedTypeSymbol.HasName(Type) || Resolving(context).Any(placement => placement.Concept!.GetType() == Type)
            : context.NamedTypeSymbol.Is(Type) || Resolving(context).Any(placement => placement.Concepts.Contains(Type));
    }

    private IEnumerable<Placement> Resolving(TypeContext context)
    {
        return context.Place.Path().SelectMany(place => place.Placement.Resolving(context.NamedTypeSymbol));
    }
}
