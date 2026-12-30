namespace ABox.Umpire.Architectures.Rules;

public sealed class Target<TEvaluator, TContext>: Chain<Target<TEvaluator, TContext>, TContext> where TEvaluator : Evaluator<TContext> where TContext : IRuleContext
{
    private readonly Rule<TContext> rule;
    private readonly Func<Type, Trait<TContext>?, TEvaluator> create;
    private Func<TEvaluator, Evaluator<TContext>> join = evaluator => evaluator;
    private TEvaluator last;

    internal Target(Rule<TContext> rule, Func<Type, Trait<TContext>?, TEvaluator> create, Type type, Trait<TContext>? trait)
    {
        this.rule = rule;
        this.create = create;
        last = create(type, trait);
        Update();
    }

    internal Target<TEvaluator, TContext> With(Func<TEvaluator, TEvaluator> change)
    {
        last = change(last);
        return Update();
    }

    private protected override Target<TEvaluator, TContext> Repeat(Operation operation, Type type, Trait<TContext>? trait)
    {
        Evaluator<TContext> before = rule.Evaluator!;
        join = evaluator => before.Join(operation, evaluator);
        last = create(type, trait);
        return Update();
    }

    private Target<TEvaluator, TContext> Update()
    {
        rule.Evaluator = join(last);
        return this;
    }
}
