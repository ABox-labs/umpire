using ABox.Umpire.Architectures;

namespace PlaceTraits.Definition;

public sealed class Handler: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Handlers";
    }
}
