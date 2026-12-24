using ABox.Umpire.Definition.Concepts;

namespace Unplaced.Definition;

public sealed class Handler: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Handlers";
    }
}
