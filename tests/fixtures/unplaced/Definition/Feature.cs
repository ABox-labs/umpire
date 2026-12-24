using ABox.Umpire.Architectures;

namespace Unplaced.Definition;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Features";
    }
}
