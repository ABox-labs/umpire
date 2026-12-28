using ABox.Umpire.Architectures;

namespace Messages.Definition;

public sealed class Shared: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.OuterRules = Propagation.Ignore;
    }
}
