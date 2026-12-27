using ABox.Umpire.Architectures;

namespace Inheritance.Definition;

public sealed class Infra: Layer
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ParentRules = Propagation.Override;
    }
}
