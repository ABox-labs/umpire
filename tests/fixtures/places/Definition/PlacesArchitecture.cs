using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;

namespace Places.Definition;

public sealed class PlacesArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.AddGroup<Feature>(Exclusive & Required)
            .Add<Handler>(Required & One)
            .And<Request>(AtMostOne);
    }
}
