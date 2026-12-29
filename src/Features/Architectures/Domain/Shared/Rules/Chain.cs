namespace ABox.Umpire.Architectures.Rules;

public abstract class Chain<TChain, TContext> where TContext : IRuleContext
{
    public TChain And<T>(Trait<TContext>? trait = null)
    {
        return And(typeof(T), trait);
    }

    public TChain And(Type type, Trait<TContext>? trait = null)
    {
        return Repeat(Operation.And, type, trait);
    }

    public TChain Or<T>(Trait<TContext>? trait = null)
    {
        return Or(typeof(T), trait);
    }

    public TChain Or(Type type, Trait<TContext>? trait = null)
    {
        return Repeat(Operation.Or, type, trait);
    }

    public TChain Nor<T>(Trait<TContext>? trait = null)
    {
        return Nor(typeof(T), trait);
    }

    public TChain Nor(Type type, Trait<TContext>? trait = null)
    {
        return Repeat(Operation.Nor, type, trait);
    }

    private protected abstract TChain Repeat(Operation operation, Type type, Trait<TContext>? trait);
}
