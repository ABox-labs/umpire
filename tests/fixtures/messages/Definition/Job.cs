using ABox.Umpire.Architectures;
using Microsoft.CodeAnalysis;

namespace Messages.Definition;

public class Job: Layer, IConceptResolver
{
    public virtual bool Resolve(INamedTypeSymbol type)
    {
        return type.Name.EndsWith("Job", StringComparison.Ordinal);
    }
}
