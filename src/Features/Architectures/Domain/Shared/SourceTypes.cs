using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;

namespace ABox.Umpire.Architectures;

internal sealed class SourceTypes(Solution solution, IReadOnlyList<Compilation> compilations)
{
    public IEnumerable<INamedTypeSymbol> All()
    {
        return compilations.SelectMany(OuterTypes).Where(namedTypeSymbol => File(namedTypeSymbol) is not null);
    }

    public string? File(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Locations
            .Select(location => location.SourceTree)
            .OfType<SyntaxTree>()
            .Select(tree => solution.GetDocument(tree) is SourceGeneratedDocument ? tree.SourceFile() : tree.FilePath)
            .FirstOrDefault(path => path is not null);
    }

    public Compilation? Compilation(INamedTypeSymbol namedTypeSymbol)
    {
        return solution.GetProject(namedTypeSymbol.ContainingAssembly)?.TryGetCompilation(out Compilation? compilation) == true ? compilation : null;
    }

    public INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        return SymbolFinder.FindSourceDefinitionAsync(namedTypeSymbol, solution).GetAwaiter().GetResult() as INamedTypeSymbol ?? namedTypeSymbol;
    }

    private static IEnumerable<INamedTypeSymbol> OuterTypes(Compilation compilation)
    {
        return compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type)
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.ContainingType is null);
    }
}
