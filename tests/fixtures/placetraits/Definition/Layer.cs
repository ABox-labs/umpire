using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements.Traits;

namespace PlaceTraits.Definition;

public class Layer: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.PlacementTrait = new Closed();
    }
}
