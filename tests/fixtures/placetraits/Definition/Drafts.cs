using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements.Traits;

namespace PlaceTraits.Definition;

public sealed class Drafts: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.PlacementTrait = new Open();
    }
}
