using System.Reflection;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Symbols;

public static class TypeSymbols
{
    public static bool Is<T>(this INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Is(typeof(T));
    }

    public static bool Is(this INamedTypeSymbol namedTypeSymbol, Type type)
    {
        return namedTypeSymbol.BaseTypes().Prepend(namedTypeSymbol).Concat(namedTypeSymbol.AllInterfaces).Any(contract => contract.HasName(type));
    }

    internal static IEnumerable<INamedTypeSymbol> BaseTypes(this INamedTypeSymbol namedTypeSymbol)
    {
        for(INamedTypeSymbol? baseType = namedTypeSymbol.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            yield return baseType;
        }
    }

    internal static bool IsFrom(this INamedTypeSymbol namedTypeSymbol, Assembly assembly)
    {
        return namedTypeSymbol.BaseTypes().Concat(namedTypeSymbol.AllInterfaces).Any(contract => contract.ContainingAssembly.Name == assembly.GetName().Name);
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
