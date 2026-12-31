using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;

namespace AppData.Definition;

public sealed record Records: PlacementTrait
{
    protected override bool Accepts(PlaceContext place, TypeContext type)
    {
        return type.NamedTypeSymbol.IsRecord;
    }
}
