using ABox.Umpire.Definition.Concepts;

namespace Unplaced.Definition;

public sealed class Storage: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Stores";
    }
}
