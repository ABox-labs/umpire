using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed class NamedType(Type type, bool isOwn = false): ConceptBase, IConceptResolver
{
    public Type Type { get; } = type;

    public bool Resolve(INamedTypeSymbol namedTypeSymbol)
    {
        return isOwn ? namedTypeSymbol.HasName(Type) : namedTypeSymbol.Is(Type);
    }
}
