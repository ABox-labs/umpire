namespace Umpire.Definition.Placements.Traits;

public sealed record Exclusive: PlacementTrait
{
    public override bool Fits(PlaceContext context)
    {
        return context.Strangers.Count == 0;
    }
}
