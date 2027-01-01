using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public abstract class Concept: ConceptBase;

public abstract class Concept<T>: ConceptBase, IConceptResolver
{
    public bool Resolve(INamedTypeSymbol type)
    {
        return type.Is<T>();
    }
}
