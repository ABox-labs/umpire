using ABox.Umpire.Architectures;
using Messages.Contracts;

namespace Messages.Definition;

public sealed class CommandConcept: Concept<ICommand>
{
    protected override void Configure(ConceptOptions conceptOptions)
    {
        conceptOptions.ParentRules = Propagation.Ignore;
    }
}
