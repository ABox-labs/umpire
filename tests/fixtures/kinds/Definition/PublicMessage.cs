using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Symbols;
using Kinds.Kernel;
using Microsoft.CodeAnalysis;

namespace Kinds.Definition;

public sealed class PublicMessage: Concept, IConceptResolver
{
    public bool Resolve(INamedTypeSymbol type)
    {
        return type.Is<IRequest>();
    }
}
