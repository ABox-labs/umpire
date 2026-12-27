using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using Contents.Kernel;

namespace Contents.Definition;

public sealed class ContentsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement app = placement.Add<App>(Exclusive);
        Placement feature = app.AddGroup<Feature>(Exclusive);
        feature.Add<SharedSlice>();
        feature.AddGroup<Slice>();
        app.AddGroup<Plugin>();
        placement.For<App>().Has<Installer>(Optional);
        placement.For<Feature>().Has<Installer>(AtMostOne);
        placement.For<Plugin>().Has<Installer>(One);
        placement.For<Slice>().Has<IHandler>().And<ICommand>(AtMostOne);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<SharedSlice>().Are(Sealed);
    }
}
