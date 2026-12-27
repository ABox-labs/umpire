using ABox.Umpire.Architectures;

namespace Contents.Definition;

public sealed class Plugin: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Plugins";
    }
}
