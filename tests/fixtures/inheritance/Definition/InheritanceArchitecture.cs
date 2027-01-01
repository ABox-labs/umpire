using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Traits;

namespace Inheritance.Definition;

public sealed class InheritanceArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.DefaultResultTrait = new Required();
    }

    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Domain>().Add<Shared>();
        placement.Add<Infra>();
        placement.Add<Host>();
        placement.Add<Storage>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Layer>().Has<IManifest>();
        ruleBook.For<Layer>().Are(Sealed & Record);
        ruleBook.For<Infra>().Are(!Sealed);
        ruleBook.For<Layer>().Denies<Layer>().InOther<Layer>();
        ruleBook.For<Layer>().Except<Infra>().Denies<Storage>();
        ruleBook.For<IMessage>().Are(Abstract);
    }
}
