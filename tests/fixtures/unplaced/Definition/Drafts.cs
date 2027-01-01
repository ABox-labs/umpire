using ABox.Umpire.Architectures;

namespace Unplaced.Definition;

public sealed class Drafts: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Sandbox";
    }
}
