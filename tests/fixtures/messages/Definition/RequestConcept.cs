using ABox.Umpire.Architectures;
using Messages.Contracts;

namespace Messages.Definition;

public sealed class RequestConcept: Concept<IRequest>
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ParentRules = Propagation.Override;
    }
}
