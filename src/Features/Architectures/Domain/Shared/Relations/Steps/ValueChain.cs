using System.ComponentModel;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class ValueChain
{
    public static TStep And<TStep, TValue>(this IChain<TStep, TValue> step, TValue value) where TStep : IChain<TStep, TValue>
    {
        return step.Join(Operation.And, value);
    }

    public static TStep Or<TStep, TValue>(this IChain<TStep, TValue> step, TValue value) where TStep : IChain<TStep, TValue>
    {
        return step.Join(Operation.Or, value);
    }

    public static TStep Nor<TStep, TValue>(this IChain<TStep, TValue> step, TValue value) where TStep : IChain<TStep, TValue>
    {
        return step.Join(Operation.Nor, value);
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static TStep Join<TStep, TValue>(this IChain<TStep, TValue> step, Operation operation, TValue value) where TStep : IChain<TStep, TValue>
    {
        step.Append(operation, value);
        return (TStep)step;
    }
}
