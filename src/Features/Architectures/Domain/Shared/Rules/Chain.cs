namespace ABox.Umpire.Architectures.Rules;

public abstract partial class Chain<TStep, TContext> where TStep : Chain<TStep, TContext> where TContext : IRuleContext
{
    private protected Chain(Action<Operation, Type, Trait<TContext>?> append)
    {
        Append = append;
    }

    private protected Action<Operation, Type, Trait<TContext>?> Append
    {
        get; set;
    }

    public TStep And(Type type, Trait<TContext>? trait = null)
    {
        return Join(Operation.And, type, trait);
    }

    public TStep Or(Type type, Trait<TContext>? trait = null)
    {
        return Join(Operation.Or, type, trait);
    }

    public TStep Nor(Type type, Trait<TContext>? trait = null)
    {
        return Join(Operation.Nor, type, trait);
    }

    private TStep Join(Operation operation, Type type, Trait<TContext>? trait)
    {
        Append(operation, type, trait);
        return (TStep)this;
    }
}
