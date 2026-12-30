namespace ABox.Umpire.Architectures.Rules;

public sealed class Target<TEvaluator, TContext>: Chain<Target<TEvaluator, TContext>, TContext> where TEvaluator : Evaluator<TContext> where TContext : IRuleContext
{
    private readonly Rule<TContext> rule;
    private readonly Func<Type, Trait<TContext>?, TEvaluator> create;

    internal Target(Rule<TContext> rule, Func<Type, Trait<TContext>?, TEvaluator> create)
    {
        this.rule = rule;
        this.create = create;
    }

    internal Target<TEvaluator, TContext> Change(Func<TEvaluator, TEvaluator> change)
    {
        rule.Evaluator = rule.Evaluator!.ChangeLast(evaluator => change((TEvaluator)evaluator));
        return this;
    }

    private protected override Target<TEvaluator, TContext> Add(Operation operation, Type type, Trait<TContext>? trait)
    {
        rule.Evaluator = rule.Evaluator!.Join(operation, create(type, trait));
        return this;
    }
}
