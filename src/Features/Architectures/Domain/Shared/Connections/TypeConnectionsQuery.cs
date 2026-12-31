using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

public sealed class TypeConnectionsQuery(Solution solution, Model<AppTypes> appTypes, IEnumerable<ConnectionKind> connectionKinds): IQuery<TypeConnections>
{
    public TypeConnections Run()
    {
        Connection[] connections = appTypes.Value.All
            .SelectMany(type => WithNested(type.Symbol))
            .SelectMany(owner => connectionKinds.SelectMany(connectionKind => connectionKind.Read(owner).SelectMany(named => NamedTypes(solution, named.Type).Select(namedTypeSymbol => new Connection(connectionKind, owner, named.Source, namedTypeSymbol, named.Position)))))
            .ToArray();
        IEqualityComparer<INamedTypeSymbol> comparer = SymbolEqualityComparer.Default;
        return new TypeConnections(connections.ToLookup(connection => connection.Owner, comparer), connections.ToLookup(connection => connection.Type, comparer));
    }

    private static IEnumerable<INamedTypeSymbol> NamedTypes(Solution solution, ITypeSymbol typeSymbol)
    {
        return typeSymbol switch
        {
            IArrayTypeSymbol arrayTypeSymbol => NamedTypes(solution, arrayTypeSymbol.ElementType),
            INamedTypeSymbol namedTypeSymbol when solution.Compilation(namedTypeSymbol) is not null => [solution.Source(namedTypeSymbol.OriginalDefinition)],
            INamedTypeSymbol namedTypeSymbol => namedTypeSymbol.TypeArguments.SelectMany(argument => NamedTypes(solution, argument)).Prepend(solution.Source(namedTypeSymbol.OriginalDefinition)),
            _ => []
        };
    }

    private static IEnumerable<INamedTypeSymbol> WithNested(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.GetTypeMembers().SelectMany(WithNested).Prepend(namedTypeSymbol);
    }
}
