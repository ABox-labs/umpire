namespace ABox.Umpire.Architectures.Rules;

public abstract record Trait<TContext> where TContext : IRuleContext
{
    public virtual string Text => GetType().Name;

    public static Trait<TContext> operator &(Trait<TContext> left, Trait<TContext> right) => new JoinedTrait<TContext>(Operation.And, left, right);

    public static Trait<TContext> operator |(Trait<TContext> left, Trait<TContext> right) => new JoinedTrait<TContext>(Operation.Or, left, right);

    public static Trait<TContext> operator !(Trait<TContext> trait) => new NotTrait<TContext>(trait);

    public abstract bool Matches(TContext context);

    internal virtual bool Includes<TTrait>() where TTrait : Trait<TContext>
    {
        return this is TTrait;
    }
}
