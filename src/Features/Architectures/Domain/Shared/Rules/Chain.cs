namespace ABox.Umpire.Architectures.Rules;

public abstract class Chain<TChain, TContext> where TContext : IRuleContext
{
    public TChain And<T>(Trait<TContext>? trait = null)
    {
        return Repeat<T>(Operation.And, trait);
    }

    public TChain Or<T>(Trait<TContext>? trait = null)
    {
        return Repeat<T>(Operation.Or, trait);
    }

    public TChain Nor<T>(Trait<TContext>? trait = null)
    {
        return Repeat<T>(Operation.Nor, trait);
    }

    private protected abstract TChain Repeat<T>(Operation operation, Trait<TContext>? trait);
}
