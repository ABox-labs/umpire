using ABox.Umpire.Architectures;

namespace Contents.Definition;

public sealed class SharedSlice: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Slices/Shared";
    }
}
