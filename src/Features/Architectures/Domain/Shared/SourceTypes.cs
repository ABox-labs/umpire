using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

internal sealed class SourceTypes(IReadOnlyList<Compilation> compilations)
{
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
}
