using Umpire.Definition.Concepts;

namespace Namespaces.Definition;

public sealed class Handler: Concept
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.Namespace = "Handlers";
    }
}
