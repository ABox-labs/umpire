using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;
using static Umpire.Definition.Placements.Traits.PlacementTraits;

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
