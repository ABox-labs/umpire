using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Separate.Definition;

public sealed class SeparateArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.DefaultUse = Verdict.Denied;
    }

    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Core>();
        placement.Add<Domain>();
        placement.Add<Contract>();
        placement.Add<View>();
        placement.Add<Report>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Exposes<Core>();
        ruleBook.For<Contract>().Exposes<Domain>();
        ruleBook.For<View>().Uses<Contract>();
        ruleBook.For<Report>().Uses<Contract>();
        ruleBook.For<Report>().Denies<Domain>();
    }
}
