namespace ABox.Umpire.Architectures.Rules;

public abstract record Trait<TContext>: RulePart<Trait<TContext>> where TContext : IRuleContext
{
    public static Trait<TContext> operator &(Trait<TContext> left, Trait<TContext> right) => left.Join(Operation.And, right);

    public static Trait<TContext> operator |(Trait<TContext> left, Trait<TContext> right) => left.Join(Operation.Or, right);

    public static Trait<TContext> operator !(Trait<TContext> trait) => new NotTrait<TContext>(trait);

    internal virtual object Topic => this;

    public bool Matches(TContext context)
    {
        if(!IsJoined)
        {
            return Check(context);
        }
        return Operation.Holds(Parts(Operation).Select(trait => trait.Matches(context)));
    }

    internal bool Includes<TTrait>() where TTrait : Trait<TContext>
    {
        if(!IsJoined)
        {
            return Contains<TTrait>();
        }
        return Parts(Operation).Any(trait => trait.Includes<TTrait>());
    }

    protected abstract bool Check(TContext context);

    private protected virtual bool Contains<TTrait>() where TTrait : Trait<TContext>
    {
        return this is TTrait;
    }
}
