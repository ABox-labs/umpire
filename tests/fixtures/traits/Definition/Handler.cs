using ABox.Umpire.Definition.Concepts;

namespace Traits.Definition;

public sealed class Handler: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Handlers";
    }
}
