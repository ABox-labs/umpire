using ABox.Umpire.Architectures;
using Microsoft.CodeAnalysis;

namespace Counts.Definition;

public sealed class Query: Concept, IConceptResolver
{
    public bool Resolve(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Name.StartsWith("Get", StringComparison.Ordinal);
    }
}
