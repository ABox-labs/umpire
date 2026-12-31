using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Counts.App.Infra.Adapter;

namespace Counts.Definition;

public sealed class CountsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement domain = placement.Add<Domain>(Closed);
        domain.Add<Shared>();
        domain.Add<Legacy>(Closed);
        domain.Add<Plugin>(Closed);
        domain.Add<Query>();
        placement.Add<Modules>(Closed).Add<Billing>();
        placement.Add<Infra>().Add<Adapter>(Closed);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Has<IInstaller>();
        ruleBook.For<Legacy>().Has<IInstaller>(Optional);
        ruleBook.For<Infra>(Own).Has<IInstaller>();
        ruleBook.For<Adapter>().Has<Socket>(Own).And<Pipe>(Optional, Own);
    }
}
