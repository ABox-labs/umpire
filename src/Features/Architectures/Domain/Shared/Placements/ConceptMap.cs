using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed class ConceptMap
{
    private readonly IReadOnlyDictionary<INamedTypeSymbol, Place> places;
    private readonly IReadOnlyList<Compilation> compilations;

    internal ConceptMap(Place root, IReadOnlyDictionary<INamedTypeSymbol, Place> places, IReadOnlyList<PlaceContext> placeContexts, IReadOnlyList<Compilation> compilations, int typesWithNoConcept)
    {
        Root = root;
        this.places = places;
        PlaceContexts = placeContexts;
        this.compilations = compilations;
        TypesWithNoConcept = typesWithNoConcept;
        Types = places.Keys.ToArray();
    }

    public IReadOnlyList<INamedTypeSymbol> Types
    {
        get;
    }

    internal Place Root
    {
        get;
    }

    internal IReadOnlyList<PlaceContext> PlaceContexts
    {
        get;
    }

    internal int TypesWithNoConcept
    {
        get;
    }

    public Place? Of(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol outer = namedTypeSymbol;
        while(outer.ContainingType is not null)
        {
            outer = outer.ContainingType;
        }
        return places.GetValueOrDefault(outer);
    }

    public INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        Compilation? compilation = Compilation(namedTypeSymbol);
        return compilation is null || SymbolEqualityComparer.Default.Equals(compilation.Assembly, namedTypeSymbol.ContainingAssembly)
            ? namedTypeSymbol
            : DocumentationCommentId.GetFirstSymbolForDeclarationId(namedTypeSymbol.GetDocumentationCommentId()!, compilation) as INamedTypeSymbol ?? namedTypeSymbol;
    }

    internal Compilation? Compilation(INamedTypeSymbol namedTypeSymbol)
    {
        return compilations.FirstOrDefault(compilation => compilation.AssemblyName == namedTypeSymbol.ContainingAssembly?.Name);
    }
}
