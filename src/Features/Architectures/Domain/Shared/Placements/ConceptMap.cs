using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed class ConceptMap(IReadOnlyDictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts, IReadOnlyList<Compilation> compilations, int typesWithNoConcept)
{
    public IReadOnlyList<INamedTypeSymbol> Types { get; } = places.Keys.ToArray();

    public IReadOnlyList<Place> Places { get; } = places.Values.Distinct().ToArray();

    public IReadOnlyList<PlaceContext> PlaceContexts { get; } = placeContexts;

    public int TypesWithNoConcept { get; } = typesWithNoConcept;

    public Place? Of(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol outer = namedTypeSymbol;
        while(outer.ContainingType is not null)
        {
            outer = outer.ContainingType;
        }
        return places.GetValueOrDefault(outer);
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
}
