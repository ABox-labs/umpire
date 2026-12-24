using ABox.Umpire.Definition.Conditions;

namespace ABox.Umpire.Definition.Placements.Traits;

public static class PlacementTraits
{
    public static PlacementTrait Required { get; } = new Required();

    public static PlacementTrait One { get; } = new One();

    public static PlacementTrait Exclusive { get; } = new Exclusive();

    public static Condition<PlaceContext> Open { get; } = new Open();

    public static PlacementTrait AtMost(int maximum)
    {
        return new AtMost(maximum);
    }
}
