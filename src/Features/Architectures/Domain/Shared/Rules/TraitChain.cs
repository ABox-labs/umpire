namespace ABox.Umpire.Architectures.Rules;

public abstract class TraitChain<TChain, TContext> where TChain : TraitChain<TChain, TContext> where TContext : IRuleContext
{
    private readonly Rule<TContext> rule;
    private readonly Func<Trait<TContext>, Evaluator<TContext>> create;

    private protected TraitChain(Rule<TContext> rule, Func<Trait<TContext>, Evaluator<TContext>> create, Trait<TContext> trait)
    {
        this.rule = rule;
        this.create = create;
        rule.Evaluator = create(trait);
    }

    public TChain And(Trait<TContext> trait)
    {
        return Repeat(Operation.And, trait);
    }

    public TChain Or(Trait<TContext> trait)
    {
        return Repeat(Operation.Or, trait);
    }

    public TChain Nor(Trait<TContext> trait)
    {
        return Repeat(Operation.Nor, trait);
    }

    private TChain Repeat(Operation operation, Trait<TContext> trait)
    {
        rule.Evaluator = rule.Evaluator!.Join(operation, create(trait));
        return (TChain)this;
    }
}
