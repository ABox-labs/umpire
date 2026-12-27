using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using Contents.Kernel;

namespace Contents.Definition;

public sealed class ContentsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement app = placement.Add<App>(Exclusive);
        app.AddGroup<Feature>(Exclusive).AddGroup<Slice>();
        app.AddGroup<Plugin>();
        placement.For<App>().Has<Installer>(Optional);
        placement.For<Feature>().Has<Installer>(AtMostOne);
        placement.For<Plugin>().Has<Installer>(One);
        placement.For<Slice>().Has<IHandler>().And<ICommand>(AtMostOne);
    }
}
