using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceTarget: Chain<PlaceTarget, PlaceContext>
{
    private readonly PlaceRule placeRule;

    internal PlaceTarget(PlaceRule placeRule)
    {
        this.placeRule = placeRule;
    }

    private protected override PlaceTarget Repeat<T>(Operation operation, Trait<PlaceContext>? trait)
    {
        placeRule.Evaluator = placeRule.Evaluator!.Join(operation, new Has(typeof(T), trait));
        return this;
    }
}
