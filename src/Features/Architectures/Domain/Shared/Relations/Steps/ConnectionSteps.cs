using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static partial class ConnectionSteps
{
    public static void InSame<T>(this Chain<ConnectionEvaluator, TypeContext> step) where T : Concept
    {
        step.Change(evaluator => evaluator with { Same = typeof(T) });
    }

    internal static Chain<ConnectionEvaluator, TypeContext> Repeat(this Chain<ConnectionEvaluator, TypeContext> step, Operation operation, Type type, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.Repeat(operation, step.Last with { Type = type, Trait = trait, Position = at });
    }

    internal static TypeSubject<ConnectionSelector> Repeat(this TypeSubject<ConnectionSelector> step, Operation operation, Type type, Trait<TypeContext>? trait = null)
    {
        return step.Repeat(operation, step.Last with { Type = type, Trait = trait });
    }

    internal static TypeTarget<ConnectionSelector> Repeat(this TypeTarget<ConnectionSelector> step, Operation operation, Type type, Trait<TypeContext>? trait = null)
    {
        return step.Repeat(operation, step.Last with { Type = type, Trait = trait });
    }
}
