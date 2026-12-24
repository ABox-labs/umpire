using ABox.Umpire.Architectures;

namespace Unplaced.Definition;

public sealed class Rules: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Definition";
    }
}
