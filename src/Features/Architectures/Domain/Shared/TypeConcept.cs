using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public abstract class TypeConcept: ConceptBase
{
    public abstract bool Resolve(INamedTypeSymbol type);
}

public abstract class Concept<T>: TypeConcept
{
    public sealed override bool Resolve(INamedTypeSymbol type)
    {
        return type.Is<T>();
    }
}
