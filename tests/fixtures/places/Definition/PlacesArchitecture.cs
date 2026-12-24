using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using static ABox.Umpire.Architectures.Placements.Descriptors.PlaceDescriptors;

namespace Places.Definition;

public sealed class PlacesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.AddGroup<Feature>(Exclusive & Required)
            .Add<Handler>(Required & One)
            .And<Request>(AtMost(1));
    }
}
