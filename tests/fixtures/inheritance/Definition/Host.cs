using ABox.Umpire.Architectures;

namespace Inheritance.Definition;

public sealed class Host: Layer
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ParentRules = Propagation.Ignore;
    }
}
