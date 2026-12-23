using ABox.Umpire.Definition.Concepts;

namespace Traits.Definition;

public sealed class Request: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Requests";
    }
}
