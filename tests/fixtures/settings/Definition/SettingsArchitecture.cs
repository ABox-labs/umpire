using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;

namespace Settings.Definition;

public sealed class SettingsArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Feature>();
        placement.Add<Storage>();
    }
}
