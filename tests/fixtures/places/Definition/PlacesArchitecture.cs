using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using static ABox.Umpire.Definition.Placements.Traits.PlacementTraits;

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
