using Umpire.Definition.Concepts;

namespace Namespaces.Definition;

public sealed class Storage: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Namespace = "Storage";
    }
}
