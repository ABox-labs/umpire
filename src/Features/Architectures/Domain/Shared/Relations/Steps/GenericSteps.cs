using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Steps;
using ABox.Umpire.Architectures.Relations.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class GenericSteps
{
    public static ConnectionTarget IsGenericArgumentOf<T>(this TypeSubject step, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.IsGenericArgumentOf(typeof(T), trait, at);
    }

    public static ConnectionTarget IsGenericArgumentOf(this TypeSubject step, Type type, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.Then(new IsNamedBy(new GenericArgument(), type, trait, at));
    }

    public static ConnectionTarget HasGenericArgument<T>(this TypeSubject step, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.HasGenericArgument(typeof(T), trait, at);
    }

    public static ConnectionTarget HasGenericArgument(this TypeSubject step, Type type, Trait<PlaceContext>? trait = null, int? at = null)
    {
        return step.Then(new Names(new GenericArgument(), type, trait, at));
    }

    public static PlaceTarget WithGenericArgument<T>(this PlaceTarget step)
    {
        return step.WithGenericArgument(typeof(T));
    }

    public static PlaceTarget WithGenericArgument(this PlaceTarget step, Type type)
    {
        return step.With(new GenericArgument(), type);
    }
}
