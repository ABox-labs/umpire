using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;

namespace PlaceTraits.Definition;

public class Layer: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Contents = Contents.Closed;
    }
}
