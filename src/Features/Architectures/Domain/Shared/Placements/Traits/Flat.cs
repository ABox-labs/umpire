using ABox.Umpire.Architectures.Relations;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Flat: PlacementTrait
{
    protected override string Words => "open to other types directly in the folder";

    protected override bool Accepts(PlaceContext place, TypeContext type)
    {
        return place.Contains(type.NamedTypeSymbol);
    }
}
