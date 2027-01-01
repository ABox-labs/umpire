using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Models;

public sealed class AppTypesQuery(Solution solution): IQuery<AppTypes>
{
    public AppTypes Run()
    {
        return new AppTypes(solution.Projects
            .Select(project => project.TryGetCompilation(out Compilation? compilation) ? compilation : null)
            .OfType<Compilation>()
            .SelectMany(compilation => compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type))
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.ContainingType is null)
            .Select(namedTypeSymbol => new { Symbol = namedTypeSymbol, File = File(solution, namedTypeSymbol) })
            .Where(type => type.File is not null)
            .Select(type => new AppType(type.Symbol, type.File!))
            .ToArray());
    }

    private static string? File(Solution solution, INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Locations
            .Select(location => location.SourceTree)
            .OfType<SyntaxTree>()
            .Select(tree => solution.GetDocument(tree) is SourceGeneratedDocument ? tree.SourceFile() : tree.FilePath)
            .FirstOrDefault(path => path is not null);
    }
}
