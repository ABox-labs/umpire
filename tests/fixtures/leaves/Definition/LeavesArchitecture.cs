using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Leaves.Shared;

namespace Leaves.Definition;

public sealed class LeavesArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.DefaultPlacementTrait = new Closed();
    }

    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Domain>(Closed).Add<MessageConcept>(One).And<Job>().And<Entity>();
        placement.Add<Infra>().Add<Job>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<MessageConcept>(!Abstract).Are(Sealed);
        ruleBook.For<Job>().And<IMessage>().Are(Record);
        ruleBook.For<Job>().Denies<Job>().InOther<Job>();
        ruleBook.For<Job>().Denies<Job>().InSame<Job>();
        ruleBook.For<Domain>().Nor<Infra>().Are(Immutable);
    }
}
