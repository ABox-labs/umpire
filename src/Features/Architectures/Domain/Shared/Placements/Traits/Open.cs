using ABox.Umpire.Architectures.Relations;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Open: PlacementTrait
{
    protected override string Words => "open to all other types";

    protected override bool Accepts(PlaceContext place, TypeContext type)
    {
        return true;
    }
}
