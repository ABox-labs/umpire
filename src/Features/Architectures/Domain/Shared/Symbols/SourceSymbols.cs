using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;

namespace ABox.Umpire.Architectures.Symbols;

public static class SourceSymbols
{
    public static Compilation? Compilation(this Solution solution, INamedTypeSymbol namedTypeSymbol)
    {
        return solution.GetProject(namedTypeSymbol.ContainingAssembly)?.TryGetCompilation(out Compilation? compilation) == true ? compilation : null;
    }

    public static INamedTypeSymbol Source(this Solution solution, INamedTypeSymbol namedTypeSymbol)
    {
        return SymbolFinder.FindSourceDefinitionAsync(namedTypeSymbol, solution).GetAwaiter().GetResult() as INamedTypeSymbol ?? namedTypeSymbol;
    }
}
