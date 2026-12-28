using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Inheritance.Definition;

public sealed class InheritanceArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Domain>().Add<Shared>();
        placement.Add<Infra>();
        placement.Add<Host>();
        placement.Add<Storage>();
        placement.For<Layer>().Has<IManifest>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Layer>().Are(Sealed & Record);
        ruleBook.For<Infra>().Are(!Sealed);
        ruleBook.For<Layer>().Denies<Layer>().InOther<Layer>();
        ruleBook.For<Layer>().Except<Infra>().Denies<Storage>();
        ruleBook.For<IMessage>().Are(Abstract);
    }
}
