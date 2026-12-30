using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static partial class ConceptSteps
{
    internal static TypeSubject<ConceptSelector> Repeat(this TypeSubject<ConceptSelector> step, Operation operation, Type type, Trait<TypeContext>? trait = null)
    {
        return step.Repeat(operation, step.Last with { Type = type, Trait = trait });
    }

    internal static TypeTarget<ConceptSelector> Repeat(this TypeTarget<ConceptSelector> step, Operation operation, Type type, Trait<TypeContext>? trait = null)
    {
        return step.Repeat(operation, step.Last with { Type = type, Trait = trait });
    }
}
