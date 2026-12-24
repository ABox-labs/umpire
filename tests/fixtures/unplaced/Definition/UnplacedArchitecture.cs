using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using static ABox.Umpire.Definition.Placements.Traits.PlacementTraits;

namespace Unplaced.Definition;

public sealed class UnplacedArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Rules>();
        placement.Add<Legacy>(Required & Open);
        placement.Add<Storage>(Exclusive);
        placement.AddGroup<Feature>().Add<Handler>();
    }
}
