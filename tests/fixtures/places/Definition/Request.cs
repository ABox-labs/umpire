using ABox.Umpire.Definition.Concepts;

namespace Places.Definition;

public sealed class Request: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Requests";
    }
}
