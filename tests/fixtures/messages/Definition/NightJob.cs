using ABox.Umpire.Architectures;
using Microsoft.CodeAnalysis;

namespace Messages.Definition;

public sealed class NightJob: Job
{
    public override bool Resolve(INamedTypeSymbol type)
    {
        return type.Name.EndsWith("NightJob", StringComparison.Ordinal);
    }

    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ParentRules = Propagation.Override;
    }
}
