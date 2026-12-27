namespace ABox.Umpire.Architectures.Rules;

public abstract class LogicChain<TChain, TContext>: Chain<TChain, TContext> where TContext : IRuleContext
{
    public TChain Or<TConcept>(params Trait<TContext>[] traits) where TConcept : Concept, new()
    {
        return Repeat<TConcept>(Operation.Or, traits);
    }

    public TChain Nor<TConcept>(params Trait<TContext>[] traits) where TConcept : Concept, new()
    {
        return Repeat<TConcept>(Operation.Nor, traits);
    }
}
