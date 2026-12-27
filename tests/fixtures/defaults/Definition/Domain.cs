using ABox.Umpire.Architectures;

namespace Defaults.Definition;

public sealed class Domain: Layer
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ApplyRulesToNested = true;
    }
}
