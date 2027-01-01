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
        Placement app = placement.Add<App>(Closed);
        Placement feature = app.AddGroup<Feature>(Closed);
        feature.Add<SharedSlice>();
        feature.AddGroup<Slice>();
        app.AddGroup<Plugin>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<App>().Has<Installer>(Optional);
        ruleBook.For<Feature>().Has<Installer>(AtMostOne);
        ruleBook.For<Plugin>().Has<Installer>(One);
        ruleBook.For<Slice>().Has<IHandler>(Required).And<ICommand>(AtMostOne);
        ruleBook.For<Slice>().Has<IHandler>(Forbidden, Sealed);
        ruleBook.For<Plugin>().Has<Installer>(Required, Sealed);
        ruleBook.For<Slice>(Sealed).Has<IHandler>(Forbidden);
        ruleBook.For<Installer>(Direct | Sealed).Are(Record);
        ruleBook.For<ICommand>().Has<IHandler>(Required);
        ruleBook.For<SharedSlice>().Are(Sealed);
    }
}
