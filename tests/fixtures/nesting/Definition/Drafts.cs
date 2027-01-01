using ABox.Umpire.Architectures;

namespace Nesting.Definition;

public sealed class Drafts: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.OuterRules = Propagation.Override;
    }
}
