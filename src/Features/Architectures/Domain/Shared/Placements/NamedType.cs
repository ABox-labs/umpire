using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed class NamedType(Type type): ConceptBase, IConceptResolver
{
    public Type Type { get; } = type;

    public bool Resolve(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Is(Type);
    }
}
