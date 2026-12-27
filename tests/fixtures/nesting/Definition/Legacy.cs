using ABox.Umpire.Architectures;

namespace Nesting.Definition;

public sealed class Legacy: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.OuterRules = Propagation.Override;
    }
}
