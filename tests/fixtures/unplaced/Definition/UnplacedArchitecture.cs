using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using static ABox.Umpire.Architectures.Placements.Descriptors.PlaceDescriptors;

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
