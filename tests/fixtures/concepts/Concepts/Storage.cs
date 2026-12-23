using ABox.Umpire.Definition.Concepts;

namespace Concepts;

public sealed class Storage: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Storage";
    }
}
