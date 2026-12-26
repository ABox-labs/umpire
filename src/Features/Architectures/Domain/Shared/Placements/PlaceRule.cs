using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public sealed class PlaceRule: Rule<PlaceContext>
{
    private readonly Placement placement;

    internal PlaceRule(Placement placement, Evaluator<PlaceContext> evaluator)
    {
        this.placement = placement;
        Evaluator = evaluator;
    }

    private protected override bool Covers(PlaceContext context)
    {
        return context.Placement == placement;
    }
}
