using ABox.Umpire.Architectures;

namespace Options.Definition;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Folder = "Features";
        conceptOptions.NameEndsWith = "Feature";
    }
}
