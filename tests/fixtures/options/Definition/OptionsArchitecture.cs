using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;

namespace Options.Definition;

public sealed class OptionsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Feature>();
    }
}
