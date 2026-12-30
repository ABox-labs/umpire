using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Traits;

internal sealed record Member(Type Type, bool IsOwn): Trait<TypeContext>
{
    protected override bool Check(TypeContext context)
    {
        return IsRealType(context.NamedTypeSymbol) || Resolving(context).Any(placement => IsOwn ? placement.Concept!.GetType() == Type : placement.Concepts.Contains(Type));
    }

    internal bool IsRealType(INamedTypeSymbol namedTypeSymbol)
    {
        return !Type.IsSubclassOf(typeof(ConceptBase)) && (IsOwn ? namedTypeSymbol.HasName(Type) : namedTypeSymbol.Is(Type));
    }

    private IEnumerable<Placement> Resolving(TypeContext context)
    {
        return context.Place.Path().SelectMany(place => place.Placement.Resolving(context.NamedTypeSymbol));
    }
}
