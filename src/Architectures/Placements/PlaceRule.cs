using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Conditions;

namespace ABox.Umpire.Architectures.Placements;

public sealed class PlaceRule: Rule<PlaceContext>
{
    private readonly Placement placement;

    internal PlaceRule(Placement placement, Condition<PlaceContext> condition)
    {
        this.placement = placement;
        Condition = condition;
    }

    private protected override bool Covers(PlaceContext context)
    {
        return context.Placement == placement;
    }
}
