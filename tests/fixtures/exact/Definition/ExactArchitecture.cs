using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Exact.Contracts;

namespace Exact.Definition;

public sealed class ExactArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement domain = placement.Add<Domain>();
        domain.Add<Shared>();
        domain.Add<Query>();
        placement.Add<Contracts>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Layer>().Exposes<Layer>();
        ruleBook.For<Domain>().Exposes<IMessage>(Direct);
        ruleBook.For<Query>(Direct).Are(Sealed);
    }
}
