using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed class PlaceSubject
{
    private readonly PlaceRule placeRule;

    internal PlaceSubject(PlaceRule placeRule)
    {
        this.placeRule = placeRule;
    }

    public PlaceTarget Has<T>(Trait<PlaceContext>? trait = null)
    {
        Then(new Has(typeof(T), trait));
        return new PlaceTarget(placeRule);
    }

    public PlaceTraits Are(Trait<PlaceContext> trait)
    {
        return new PlaceTraits(placeRule, trait);
    }

    public void Then(Evaluator<PlaceContext> evaluator)
    {
        placeRule.Evaluator = evaluator;
    }
}
