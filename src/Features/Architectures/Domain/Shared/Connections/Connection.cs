using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

internal sealed record Connection(INamedTypeSymbol Owner, INamedTypeSymbol Source, INamedTypeSymbol Type, int Position)
{
    public bool IsAt(int? position)
    {
        return position is null || position == Position;
    }
}
