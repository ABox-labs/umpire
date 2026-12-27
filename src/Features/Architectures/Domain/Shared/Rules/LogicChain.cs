namespace ABox.Umpire.Architectures.Rules;

public abstract class LogicChain<TChain, TContext>: Chain<TChain, TContext, object> where TContext : IRuleContext
{
    public TChain Or<T>(params Trait<TContext>[] traits) where T : notnull
    {
        return Repeat<T>(Operation.Or, traits);
    }

    public TChain Nor<T>(params Trait<TContext>[] traits) where T : notnull
    {
        return Repeat<T>(Operation.Nor, traits);
    }
}
