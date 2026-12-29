using Microsoft.CodeAnalysis;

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
        return compilations.FirstOrDefault(compilation => compilation.AssemblyName == namedTypeSymbol.ContainingAssembly?.Name);
    }

    public INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        Compilation? compilation = Compilation(namedTypeSymbol);
        return compilation is null || SymbolEqualityComparer.Default.Equals(compilation.Assembly, namedTypeSymbol.ContainingAssembly)
            ? namedTypeSymbol
            : DocumentationCommentId.GetFirstSymbolForDeclarationId(namedTypeSymbol.GetDocumentationCommentId()!, compilation) as INamedTypeSymbol ?? namedTypeSymbol;
    }

    private static IEnumerable<INamedTypeSymbol> OuterTypes(Compilation compilation)
    {
        return compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type)
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.ContainingType is null);
    }
}
