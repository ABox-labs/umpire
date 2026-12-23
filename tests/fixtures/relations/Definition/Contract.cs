using ABox.Umpire.Definition.Concepts;

namespace Relations.Definition;

public sealed class Contract: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Contracts";
    }
}
