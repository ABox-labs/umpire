using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class ValueStep<TValue, TContext>: IChain<ValueStep<TValue, TContext>, TValue> where TContext : IRuleContext
{
    private readonly Action<Operation, TValue> append;

    internal ValueStep(Rule<TContext> rule, Func<TValue, Evaluator<TContext>> create)
    {
        append = (operation, value) => rule.Evaluator = rule.Evaluator!.Join(operation, create(value));
    }

    Action<Operation, TValue> IChain<ValueStep<TValue, TContext>, TValue>.Append => append;
}
