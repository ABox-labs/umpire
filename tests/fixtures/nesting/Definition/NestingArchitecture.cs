using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Nesting.Definition;

public sealed class NestingArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement domain = placement.Add<Domain>();
        domain.Add<Shared>();
        domain.Add<Drafts>();
        domain.Add<Plugin>();
        domain.Add<Closed>().Add<Inner>();
        placement.Add<Storage>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Or<Storage>().Are(Sealed & Record);
        ruleBook.For<Domain>().Denies<Storage>();
        ruleBook.For<Shared>().Are(!Sealed);
        ruleBook.For<Shared>().Or<Plugin>().Denies<Domain>();
        ruleBook.For<Drafts>().Are(!Sealed);
        ruleBook.For<Drafts>().Are(!Record | Abstract);
        ruleBook.For<Drafts>().Exposes<Storage>();
        ruleBook.For<Storage>().Denies<Domain>(Direct);
        ruleBook.For<Domain>(WithNested).NameEndsWith("e");
        ruleBook.For<Drafts>().NameEndsWith("Order");
        ruleBook.For<Domain>(WithNested).Has(typeof(ICloneable), Required);
    }
}
