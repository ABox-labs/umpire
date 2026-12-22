using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Settings.Definition;

public sealed class SettingsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Feature>();
        placement.Add<Storage>();
    }
}
