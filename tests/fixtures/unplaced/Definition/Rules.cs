using ABox.Umpire.Definition.Concepts;

namespace Unplaced.Definition;

public sealed class Rules: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Definition";
    }
}
