using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public static class PlaceEvaluators
{
    public static Evaluator<PlaceContext> Required { get; } = new Required();

    public static Evaluator<PlaceContext> One { get; } = new One();

    public static Evaluator<PlaceContext> Exclusive { get; } = new Exclusive();

    public static Evaluator<PlaceContext> Open { get; } = new Open();

    public static Evaluator<PlaceContext> AtMost(int maximum)
    {
        return new AtMost(maximum);
    }
}
