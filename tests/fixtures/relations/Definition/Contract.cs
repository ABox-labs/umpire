using ABox.Umpire.Architectures;

namespace Relations.Definition;

public sealed class Contract: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Contracts";
    }
}
