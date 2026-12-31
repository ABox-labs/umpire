using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;

namespace PlaceTraits.Definition;

public sealed class PlaceTraitsArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.Root = "App";
    }

    protected override void DefinePlacement(Placement placement)
    {
        Placement domain = placement.Add<Domain>();
        domain.Add<Shared>();
        domain.Add<Legacy>();
        placement.Add<Storage>(Open);
        placement.AddGroup<Feature>(Closed, AtMostOne).Add<Handler>(One);
    }
}
