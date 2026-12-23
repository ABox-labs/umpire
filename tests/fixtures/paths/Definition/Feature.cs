using ABox.Umpire.Definition.Concepts;

namespace Paths.Definition;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "App/Features";
    }
}
