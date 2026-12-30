using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed partial class PlaceSubject
{
    private readonly PlaceRule placeRule;

    internal PlaceSubject(PlaceRule placeRule)
    {
        this.placeRule = placeRule;
    }

    public EvaluatorStep<TEvaluator, PlaceContext> Then<TEvaluator>(TEvaluator evaluator) where TEvaluator : Evaluator<PlaceContext>
    {
        placeRule.Evaluator = evaluator;
        return new EvaluatorStep<TEvaluator, PlaceContext>(placeRule);
    }

    internal ValueStep<TValue, PlaceContext> Then<TValue>(Func<TValue, Evaluator<PlaceContext>> create, TValue value)
    {
        placeRule.Evaluator = create(value);
        return new ValueStep<TValue, PlaceContext>(placeRule, create);
    }

    internal Target<TEvaluator, PlaceContext> Then<TEvaluator>(Func<Type, Trait<PlaceContext>?, TEvaluator> create, Type type, Trait<PlaceContext>? trait) where TEvaluator : Evaluator<PlaceContext>
    {
        placeRule.Evaluator = create(type, trait);
        return new Target<TEvaluator, PlaceContext>(placeRule, create);
    }
}
