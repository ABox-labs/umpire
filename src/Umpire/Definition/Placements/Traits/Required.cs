namespace Umpire.Definition.Placements.Traits;

public sealed record Required: PlacementTrait
{
    public override bool Fits(PlaceContext context)
    {
        return context.Count > 0;
    }
}
