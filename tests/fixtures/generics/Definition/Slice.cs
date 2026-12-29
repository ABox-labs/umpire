using ABox.Umpire.Architectures;

namespace Generics.Definition;

public sealed class Slice: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Slices";
    }
}
