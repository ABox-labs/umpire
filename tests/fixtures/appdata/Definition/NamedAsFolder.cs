using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;

namespace AppData.Definition;

public sealed record NamedAsFolder: PlacementTrait
{
    protected override void WriteFinding(Finding finding)
    {
        finding.Append("Fix: Give the type the name of its folder.");
    }

    protected override bool Accepts(PlaceContext place, TypeContext type)
    {
        return type.Name == Path.GetFileName(place.Name);
    }
}
