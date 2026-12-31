using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;

namespace Unplaced.Definition;

public sealed class UnplacedArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Rules>();
        placement.Add<Legacy>(Open, Required);
        placement.Add<Storage>(Closed);
        placement.AddGroup<Feature>().Add<Handler>();
    }
}
