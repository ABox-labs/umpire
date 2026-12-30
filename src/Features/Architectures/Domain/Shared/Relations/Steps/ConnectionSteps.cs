using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class ConnectionSteps
{
    public static void InSame<T>(this EvaluatorStep<ConnectionEvaluator, TypeContext> step) where T : Concept
    {
        step.Change(evaluator => evaluator with { Same = typeof(T) });
    }
}
