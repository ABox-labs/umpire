using ABox.Umpire.Definition.Conditions;

namespace ABox.Umpire.Definition.Placements.Traits;

public sealed record Open: Condition<PlaceContext>
{
    public override bool Fits(PlaceContext context)
    {
        return true;
    }
}
