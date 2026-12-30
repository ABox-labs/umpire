namespace ABox.Umpire.Architectures.Rules;

public abstract partial class Chain<TStep, TContext> where TContext : IRuleContext
{
    public TStep And(Type type, Trait<TContext>? trait = null)
    {
        return Add(Operation.And, type, trait);
    }

    public TStep Or(Type type, Trait<TContext>? trait = null)
    {
        return Add(Operation.Or, type, trait);
    }

    public TStep Nor(Type type, Trait<TContext>? trait = null)
    {
        return Add(Operation.Nor, type, trait);
    }

    private protected abstract TStep Add(Operation operation, Type type, Trait<TContext>? trait);
}
