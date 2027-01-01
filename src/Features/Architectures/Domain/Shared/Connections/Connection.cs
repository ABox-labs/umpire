using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

public sealed record Connection(ConnectionKind Kind, INamedTypeSymbol Owner, INamedTypeSymbol Source, INamedTypeSymbol Type, int Position)
{
    public bool IsFrom(Type type)
    {
        return Kind.IsFrom(this, type);
    }

    internal bool IsAt(int? position)
    {
        return position is null || position == Position;
    }
}
