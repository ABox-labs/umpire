using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules;

namespace Relations.Definition;

public sealed class RelationsArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.DefaultUse = Verdict.Denied;
    }

    protected override void DefinePlacement(Placement placement)
    {
        placement.AddGroup<Feature>()
            .AddGroup<Slice>()
            .And<Storage>();
        placement.Add<Storage>();
        placement.Add<Contract>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Slice>().Denies<Slice>().InOther<Feature>();
        ruleBook.For<Slice>().Exposes<Storage>().Under<Feature>();
        ruleBook.For<Slice>().Exposes<Contract>();
        ruleBook.For<Storage>().Under<Feature>().Denies<Contract>();
        ruleBook.For<Storage>().Denies<Feature>().And<Slice>();
        ruleBook.For<Feature>().Denies<Contract>();
    }
}
