using System.ComponentModel;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class EvaluatorStep<TEvaluator, TContext> where TEvaluator : Evaluator<TContext> where TContext : IRuleContext
{
    private readonly Rule<TContext> rule;

    internal EvaluatorStep(Rule<TContext> rule)
    {
        this.rule = rule;
    }

    internal TEvaluator Last => (TEvaluator)rule.Evaluator!.Last;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public EvaluatorStep<TEvaluator, TContext> Join(Operation operation, TEvaluator evaluator)
    {
        rule.Evaluator = rule.Evaluator!.Join(operation, evaluator);
        return this;
    }

    internal EvaluatorStep<TEvaluator, TContext> ChangeLast(Func<TEvaluator, TEvaluator> change)
    {
        rule.Evaluator = rule.Evaluator!.ChangeLast(evaluator => change((TEvaluator)evaluator));
        return this;
    }

    internal void Change(Func<TEvaluator, TEvaluator> change)
    {
        rule.Evaluator = rule.Evaluator!.Change(evaluator => change((TEvaluator)evaluator));
    }
}
