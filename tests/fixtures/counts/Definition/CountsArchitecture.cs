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
        domain.Add<Drafts>(Closed);
        domain.Add<Plugin>(Closed);
        domain.Add<Query>();
        placement.Add<Modules>(Closed).Add<Billing>();
        placement.Add<Infra>().Add<Adapter>(Closed);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Has<IInstaller>();
        ruleBook.For<Drafts>().Has<IInstaller>(Optional);
        ruleBook.For<Infra>(Direct).Has<IInstaller>();
        ruleBook.For<Adapter>().Has<Socket>(Direct).And<Pipe>(Optional, Direct);
    }
}
