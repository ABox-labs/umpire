using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class GenericSteps
{
    public static GenericTarget IsGenericArgumentOf<T>(this TypeSubject step, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.IsGenericArgumentOf(typeof(T), trait, at);
    }

    public static GenericTarget IsGenericArgumentOf(this TypeSubject step, Type type, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.Then(new IsGenericArgumentOf(type, trait, at));
    }

    public static GenericTarget HasGenericArgument<T>(this TypeSubject step, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.HasGenericArgument(typeof(T), trait, at);
    }

    public static GenericTarget HasGenericArgument(this TypeSubject step, Type type, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.Then(new HasGenericArgument(type, trait, at));
    }
}
