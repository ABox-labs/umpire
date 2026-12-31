using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

public sealed record GenericArgument: ConnectionKind
{
    internal override string Name => "generic argument";

    internal override IEnumerable<NamedType> Read(INamedTypeSymbol owner)
    {
        return owner.BaseTypes().Concat(owner.AllInterfaces)
            .SelectMany(contract => contract.TypeArguments.Select((argument, position) => new NamedType(contract, argument, position)))
            .Where(named => !SymbolEqualityComparer.Default.Equals(named.Type, owner));
    }

    internal override bool IsFrom(Connection connection, Type type)
    {
        return type.IsGenericType ? connection.Source.HasName(type) : connection.Source.Is(type);
    }
}
