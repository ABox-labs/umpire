using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

public sealed record TypeConnectionsQuery(ConnectionKind ConnectionKind): IQuery<TypeConnections>
{
    public TypeConnections Run(AppModel appModel)
    {
        Connection[] connections = appModel.Get(new AppTypesQuery()).All
            .SelectMany(type => WithNested(type.Symbol))
            .SelectMany(owner => ConnectionKind.Read(owner).SelectMany(named => NamedTypes(appModel.Solution, named.Type).Select(namedTypeSymbol => new Connection(ConnectionKind, owner, named.Source, namedTypeSymbol, named.Position))))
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
