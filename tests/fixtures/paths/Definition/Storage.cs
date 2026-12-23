using ABox.Umpire.Definition.Concepts;

namespace Paths.Definition;

public sealed class Storage: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "App/Storage";
    }
}
