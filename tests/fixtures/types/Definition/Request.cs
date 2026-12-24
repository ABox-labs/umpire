using ABox.Umpire.Architectures;

namespace Types.Definition;

public sealed class Request: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Requests";
    }
}
