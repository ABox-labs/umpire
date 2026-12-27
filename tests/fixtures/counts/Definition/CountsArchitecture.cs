using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using Counts.App.Infra.Adapter;

namespace Counts.Definition;

public sealed class CountsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement domain = placement.Add<Domain>();
        domain.Add<Shared>();
        domain.Add<Legacy>();
        domain.Add<Query>();
        placement.Add<Infra>().Add<Adapter>();
        placement.For<Domain>().Has<IInstaller>();
        placement.For<Legacy>().Has<IInstaller>(Optional);
        placement.For<Infra>(Own).Has<IInstaller>();
        placement.For<Adapter>().Has<Socket>(Own).And<Pipe>(Own & Optional);
    }
}
