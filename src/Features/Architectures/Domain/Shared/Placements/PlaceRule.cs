using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public sealed class PlaceRule: Rule<PlaceContext>
{
    private readonly Func<PlaceContext, bool> covers;

    internal PlaceRule(Func<PlaceContext, bool> covers, Evaluator<PlaceContext> evaluator)
    {
        this.covers = covers;
        Evaluator = evaluator;
    }

    private protected override bool Covers(PlaceContext context)
    {
        return covers(context);
    }
}
