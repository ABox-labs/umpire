namespace Umpire.Definition.Placements.Traits;

public sealed record AtMost(int Maximum): PlacementTrait
{
    public override string Text => $"AtMost({Maximum})";

    public override bool Fits(PlaceContext context)
    {
        return context.Count <= Maximum;
    }
}
