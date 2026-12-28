using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public static class TypeSymbols
{
    public static bool Is<T>(this INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Is(typeof(T));
    }

    internal static bool Is(this INamedTypeSymbol namedTypeSymbol, Type type)
    {
        for(INamedTypeSymbol? baseType = namedTypeSymbol; baseType is not null; baseType = baseType.BaseType)
        {
            if(baseType.HasName(type))
            {
                return true;
            }
        }
        return namedTypeSymbol.AllInterfaces.Any(contract => contract.HasName(type));
    }

    internal static bool HasName(this INamedTypeSymbol namedTypeSymbol, Type type)
    {
        if(namedTypeSymbol.MetadataName != type.Name)
        {
            return false;
        }
        if(namedTypeSymbol.ContainingType is INamedTypeSymbol containingType)
        {
            return type.DeclaringType is not null && containingType.HasName(type.DeclaringType);
        }
        return type.DeclaringType is null && Namespace(namedTypeSymbol.ContainingNamespace) == type.Namespace;
    }

    private static string? Namespace(INamespaceSymbol namespaceSymbol)
    {
        return namespaceSymbol.IsGlobalNamespace ? null : namespaceSymbol.ToDisplayString();
    }
}
