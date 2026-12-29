using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

public sealed class TypeConnections
{
    private readonly IEnumerable<INamedTypeSymbol> namedTypeSymbols;
    private readonly SourceTypes sourceTypes;
    private readonly Dictionary<ConnectionKind, ILookup<INamedTypeSymbol, Connection>> byType = new();

    internal TypeConnections(IEnumerable<INamedTypeSymbol> namedTypeSymbols, SourceTypes sourceTypes)
    {
        this.namedTypeSymbols = namedTypeSymbols;
        this.sourceTypes = sourceTypes;
    }

    public IEnumerable<Connection> From(ConnectionKind connectionKind, INamedTypeSymbol owner)
    {
        return connectionKind.Read(owner)
            .SelectMany(named => NamedTypes(named.Type).Select(namedTypeSymbol => new Connection(connectionKind, owner, named.Source, namedTypeSymbol, named.Position)));
    }

    public IEnumerable<Connection> To(ConnectionKind connectionKind, INamedTypeSymbol namedTypeSymbol)
    {
        if(!byType.TryGetValue(connectionKind, out ILookup<INamedTypeSymbol, Connection>? connections))
        {
            connections = namedTypeSymbols.SelectMany(WithNested)
                .SelectMany(owner => From(connectionKind, owner))
                .ToLookup(connection => connection.Type, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default);
            byType.Add(connectionKind, connections);
        }
        return connections[namedTypeSymbol];
    }

    private IEnumerable<INamedTypeSymbol> NamedTypes(ITypeSymbol typeSymbol)
    {
        return typeSymbol switch
        {
            IArrayTypeSymbol arrayTypeSymbol => NamedTypes(arrayTypeSymbol.ElementType),
            INamedTypeSymbol namedTypeSymbol when sourceTypes.Compilation(namedTypeSymbol) is not null => [Source(namedTypeSymbol)],
            INamedTypeSymbol namedTypeSymbol => namedTypeSymbol.TypeArguments.SelectMany(NamedTypes).Prepend(Source(namedTypeSymbol)),
            _ => []
        };
    }

    private INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        return sourceTypes.Source(namedTypeSymbol.OriginalDefinition);
    }

    private static IEnumerable<INamedTypeSymbol> WithNested(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.GetTypeMembers().SelectMany(WithNested).Prepend(namedTypeSymbol);
    }
}
