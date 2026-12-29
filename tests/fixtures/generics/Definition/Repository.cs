using ABox.Umpire.Architectures;

namespace Generics.Definition;

public sealed class Repository: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Storage";
    }
}
