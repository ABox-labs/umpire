using ABox.Umpire.Architectures.Relations;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Closed: PlacementTrait
{
    protected override string Words => "closed to other types";

    protected override bool Accepts(PlaceContext place, TypeContext type)
    {
        return false;
    }
}
