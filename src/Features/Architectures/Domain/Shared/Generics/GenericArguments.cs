using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Generics;

internal sealed class GenericArguments
{
    private readonly SourceTypes sourceTypes;
    private readonly Lazy<ILookup<INamedTypeSymbol, GenericArgument>> byType;

    public GenericArguments(IEnumerable<INamedTypeSymbol> namedTypeSymbols, SourceTypes sourceTypes)
    {
        this.sourceTypes = sourceTypes;
        byType = new Lazy<ILookup<INamedTypeSymbol, GenericArgument>>(() => namedTypeSymbols
            .SelectMany(WithNested)
            .SelectMany(Of)
            .ToLookup(genericArgument => genericArgument.Type, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default));
    }

    public IEnumerable<GenericArgument> Of(INamedTypeSymbol owner)
    {
        return Contracts(owner).SelectMany(contract => contract.TypeArguments
            .SelectMany((argument, position) => NamedTypes(argument).Select(namedTypeSymbol => new GenericArgument(owner, contract, namedTypeSymbol, position))));
    }

    public IEnumerable<GenericArgument> With(INamedTypeSymbol argument)
    {
        return byType.Value[argument];
    }

    private IEnumerable<INamedTypeSymbol> NamedTypes(ITypeSymbol argument)
    {
        return argument switch
        {
            IArrayTypeSymbol arrayTypeSymbol => NamedTypes(arrayTypeSymbol.ElementType),
            INamedTypeSymbol namedTypeSymbol when IsInApp(namedTypeSymbol) => [Source(namedTypeSymbol)],
            INamedTypeSymbol namedTypeSymbol => namedTypeSymbol.TypeArguments.SelectMany(NamedTypes).Prepend(Source(namedTypeSymbol)),
            _ => []
        };
    }

    private bool IsInApp(INamedTypeSymbol namedTypeSymbol)
    {
        return sourceTypes.Compilation(namedTypeSymbol) is not null;
    }

    private INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        return sourceTypes.Source(namedTypeSymbol.OriginalDefinition);
    }

    private static IEnumerable<INamedTypeSymbol> Contracts(INamedTypeSymbol owner)
    {
        for(INamedTypeSymbol? baseType = owner.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            yield return baseType;
        }
        foreach(INamedTypeSymbol contract in owner.AllInterfaces)
        {
            yield return contract;
        }
    }

    private static IEnumerable<INamedTypeSymbol> WithNested(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.GetTypeMembers().SelectMany(WithNested).Prepend(namedTypeSymbol);
    }
}
