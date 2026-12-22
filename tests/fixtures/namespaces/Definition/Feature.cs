using Umpire.Definition.Concepts;

namespace Namespaces.Definition;

public sealed class Feature: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Namespace = "Features";
    }
}
