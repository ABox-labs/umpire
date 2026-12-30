using ABox.Umpire.Architectures;
using Microsoft.CodeAnalysis;

namespace Messages.Definition;

public class Job: TypeConcept
{
    public override bool Resolve(INamedTypeSymbol type)
    {
        return type.Name.EndsWith("Job", StringComparison.Ordinal);
    }
}
