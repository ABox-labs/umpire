namespace Umpire.Definition.Placements.Traits;

public sealed record One: PlacementTrait
{
    public override bool Fits(PlaceContext context)
    {
        return context.Count == 1;
    }
}
