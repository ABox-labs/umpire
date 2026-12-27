namespace ABox.Umpire.Architectures.Rules;

public abstract class Chain<TChain, TContext> where TContext : IRuleContext
{
    public TChain And<TConcept>(params Trait<TContext>[] traits) where TConcept : Concept, new()
    {
        return Repeat<TConcept>(Operation.And, traits);
    }

    private protected abstract TChain Repeat<TConcept>(Operation operation, Trait<TContext>[] traits) where TConcept : Concept, new();
}
