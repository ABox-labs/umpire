using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Generics;

internal sealed record GenericArgument(INamedTypeSymbol Owner, INamedTypeSymbol Contract, INamedTypeSymbol Type, int Position)
{
    public bool IsAt(int? position)
    {
        return position is null || position == Position;
    }
}
