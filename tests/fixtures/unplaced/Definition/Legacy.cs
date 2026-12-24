using ABox.Umpire.Architectures;

namespace Unplaced.Definition;

public sealed class Legacy: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Archive";
    }
}
