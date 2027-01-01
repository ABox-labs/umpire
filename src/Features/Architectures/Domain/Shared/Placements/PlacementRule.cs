using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

internal sealed class PlacementRule(Placement placement): Rule<PlaceContext>
{
    internal override bool Covers(PlaceContext context)
    {
        return context.Placement == placement && context.IsGroup == placement.Group;
    }
}
