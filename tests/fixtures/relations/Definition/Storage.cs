using ABox.Umpire.Architectures;

namespace Relations.Definition;

public sealed class Storage: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Storage";
    }
}
