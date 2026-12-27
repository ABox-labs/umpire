namespace ABox.Umpire.Architectures.Rules;

public abstract class Chain<TChain, TContext, TItem> where TContext : IRuleContext
{
    public TChain And<T>(params Trait<TContext>[] traits) where T : TItem
    {
        return Repeat<T>(Operation.And, traits);
    }

    private protected abstract TChain Repeat<T>(Operation operation, Trait<TContext>[] traits) where T : TItem;
}
