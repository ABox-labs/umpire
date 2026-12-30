using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public abstract partial class TypeTarget
{
    private protected TypeTarget(Chain<RelationEvaluator, TypeContext> chain)
    {
        Chain = chain;
    }

    private protected Chain<RelationEvaluator, TypeContext> Chain
    {
        get;
    }

    internal TypeTarget<TSelector> Limit<TSelector>(TSelector selector) where TSelector : Selector
    {
        return new TypeTarget<TSelector>(Chain.Change(evaluator => evaluator.With(evaluator.Relation.Target.Limit(selector))));
    }
}
