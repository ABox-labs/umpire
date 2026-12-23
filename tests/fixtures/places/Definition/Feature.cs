using ABox.Umpire.Definition.Concepts;

namespace Places.Definition;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Features";
    }
}
