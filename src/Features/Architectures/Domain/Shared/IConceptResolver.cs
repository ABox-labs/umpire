using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public interface IConceptResolver
{
    bool Resolve(INamedTypeSymbol type);
}
