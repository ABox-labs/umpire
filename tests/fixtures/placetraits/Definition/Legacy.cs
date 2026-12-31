using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;

namespace PlaceTraits.Definition;

public sealed class Legacy: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Contents = Contents.Open;
    }
}
