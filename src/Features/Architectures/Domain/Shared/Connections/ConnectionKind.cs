using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

public abstract record ConnectionKind
{
    internal abstract string Name
    {
        get;
    }

    internal abstract IEnumerable<NamedType> Read(INamedTypeSymbol owner);

    internal abstract bool IsFrom(Connection connection, Type type);
}
