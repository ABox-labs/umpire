using ABox.Umpire.Architectures;

namespace PlaceTraits.Definition;

public sealed class Legacy: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.OuterRules = Propagation.Override;
    }
}
