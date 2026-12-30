using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using Counts.App.Infra.Adapter;

namespace Counts.Definition;

public sealed class CountsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement domain = placement.Add<Domain>(Closed);
        domain.Add<Shared>();
        domain.Add<Legacy>(Closed);
        domain.Add<Plugin>(Closed);
        placement.Add<Modules>(Closed).Add<Billing>();
        placement.Add<Infra>().Add<Adapter>(Closed);
        placement.For<Domain>().Has<IInstaller>();
        placement.For<Domain>(Own).Has<Query>(Optional);
        placement.For<Legacy>().Has<IInstaller>(Optional);
        placement.For<Infra>(Own).Has<IInstaller>();
        placement.For<Adapter>().Has<Socket>(Own).And<Pipe>(Own & Optional);
    }
}
