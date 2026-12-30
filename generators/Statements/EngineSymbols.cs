using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Generators.Statements;

internal static class EngineSymbols
{
    public const string Namespace = "ABox.Umpire.Architectures";

    public static bool IsInEngine(this INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.ContainingAssembly.Name == "ABox.Umpire" && namedTypeSymbol.ContainingNamespace.ToDisplayString().StartsWith(Namespace, StringComparison.Ordinal);
    }

    public static bool IsArchitecture(this INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Name == "Architecture" && namedTypeSymbol.IsInEngine();
    }
}
