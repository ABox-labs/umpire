using ABox.Umpire.Architectures;
using Microsoft.CodeAnalysis;

namespace Leaves.Definition;

public sealed class Job: Concept, IConceptResolver
{
    public bool Resolve(INamedTypeSymbol type)
    {
        return type.Name.EndsWith("Job", StringComparison.Ordinal);
    }
}
