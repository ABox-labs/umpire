using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Steps;

public sealed partial class PlaceSubject
{
    private readonly PlaceRule placeRule;

    internal PlaceSubject(PlaceRule placeRule)
    {
        this.placeRule = placeRule;
    }

    public Chain<TEvaluator, PlaceContext> Then<TEvaluator>(TEvaluator evaluator) where TEvaluator : Evaluator<PlaceContext>
    {
        return new Chain<TEvaluator, PlaceContext>(placeRule, evaluator);
    }
}
