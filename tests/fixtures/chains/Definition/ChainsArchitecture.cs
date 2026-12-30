using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;

namespace Chains.Definition;

public sealed class ChainsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Model>(Required & !One)
            .And<Store>()
            .And<Job>()
            .And<Report>()
            .And<View>();
        placement.AddGroup<Module>().Add<Panel>();
        placement.AddGroup<Screen>().Add<Panel>();
        placement.For<View>().NameEndsWith("View").Or("Page");
        placement.For<Job>().NameEndsWith("Task").Or("Work");
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Job>().Or<Report>().Are(Record | Sealed);
        ruleBook.For<View>().Are(Record).Or(Sealed);
        ruleBook.For<Report>().Are((Record | Sealed) & !Abstract);
        ruleBook.For<Store>().Are(Record | (Sealed & Abstract));
        ruleBook.For<Job>().Denies<Model>().And<Store>(Abstract);
        ruleBook.For<Report>().Denies<Model>().Or<Store>();
        ruleBook.For<View>(Sealed).Uses<Model>().Nor<Store>();
        ruleBook.For<Panel>().Denies<Panel>().And<Module>().InOther<Module>();
        ruleBook.For<Panel>().Under<Module>().Or<Screen>().Denies<Store>();
        ruleBook.For<Model>().Nor<Store>().Nor<Job>().Denies<Report>();
    }
}
