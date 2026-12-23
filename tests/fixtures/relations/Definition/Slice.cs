using ABox.Umpire.Definition.Concepts;

namespace Relations.Definition;

public sealed class Slice: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Slices";
    }
}
