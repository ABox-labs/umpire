using ABox.Umpire.Architectures;

namespace Inheritance.Definition;

public sealed class Shared: Layer
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.OuterRules = Propagation.Override;
    }
}
