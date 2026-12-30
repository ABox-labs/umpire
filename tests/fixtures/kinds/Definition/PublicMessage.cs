using ABox.Umpire.Architectures;
using Kinds.Kernel;
using Microsoft.CodeAnalysis;

namespace Kinds.Definition;

public sealed class PublicMessage: TypeConcept
{
    public override bool Resolve(INamedTypeSymbol type)
    {
        return type.Is<IRequest>();
    }
}
