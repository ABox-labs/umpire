using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed partial class PlaceSubject
{
    private readonly PlaceRule placeRule;

    internal PlaceSubject(PlaceRule placeRule)
    {
        this.placeRule = placeRule;
    }

    internal string? Subject => placeRule.Subject;

    public void Then(Evaluator<PlaceContext> evaluator)
    {
        placeRule.Evaluator = evaluator;
    }

    internal PlaceTraits Then(Func<Trait<PlaceContext>, Evaluator<PlaceContext>> create, Trait<PlaceContext> trait)
    {
        return new PlaceTraits(placeRule, create, trait);
    }

    internal Target<TEvaluator, PlaceContext> Then<TEvaluator>(Func<Type, Trait<PlaceContext>?, TEvaluator> create, Type type, Trait<PlaceContext>? trait) where TEvaluator : Evaluator<PlaceContext>
    {
        return new Target<TEvaluator, PlaceContext>(placeRule, create, type, trait);
    }
}
