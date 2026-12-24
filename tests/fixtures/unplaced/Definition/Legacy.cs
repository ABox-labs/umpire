using ABox.Umpire.Definition.Concepts;

namespace Unplaced.Definition;

public sealed class Legacy: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Archive";
    }
}
