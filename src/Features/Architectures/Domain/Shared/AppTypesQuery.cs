using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public sealed record AppTypesQuery: IQuery<AppTypes>
{
    public AppTypes Run(AppModel appModel)
    {
        return new AppTypes(appModel.Solution.Projects
            .Select(project => project.TryGetCompilation(out Compilation? compilation) ? compilation : null)
            .OfType<Compilation>()
            .SelectMany(compilation => compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type))
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.ContainingType is null)
            .Select(namedTypeSymbol => new { Symbol = namedTypeSymbol, File = File(appModel.Solution, namedTypeSymbol) })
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
