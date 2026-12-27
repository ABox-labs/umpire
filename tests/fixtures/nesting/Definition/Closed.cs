using ABox.Umpire.Architectures;

namespace Nesting.Definition;

public sealed class Closed: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ApplyRulesToNested = false;
    }
}
