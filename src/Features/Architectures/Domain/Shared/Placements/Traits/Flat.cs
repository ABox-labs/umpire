using ABox.Umpire.Architectures.Relations;

namespace ABox.Umpire.Architectures.Placements.Traits;

public sealed record Flat: PlacementTrait
{
    protected override bool Accepts(PlaceContext place, TypeContext type)
    {
        return place.Contains(type.NamedTypeSymbol);
    }
}
