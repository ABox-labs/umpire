using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Options.Definition;

public sealed class OptionsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Feature>();
    }
}
