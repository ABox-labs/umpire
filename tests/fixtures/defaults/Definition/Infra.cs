using ABox.Umpire.Architectures;

namespace Defaults.Definition;

public sealed class Infra: Layer
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ParentRules = Propagation.Apply;
    }
}
