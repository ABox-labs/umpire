using ABox.Umpire.Architectures;

namespace Nesting.Definition;

public sealed class Plugin: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.OuterRules = Propagation.Ignore;
    }
}
