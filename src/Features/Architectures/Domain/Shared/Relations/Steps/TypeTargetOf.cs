using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget<TSelector>: TypeTarget where TSelector : Selector
{
    internal TypeTarget(Chain<RelationEvaluator, TypeContext> chain) : base(chain)
    {
    }

    internal TSelector Last => (TSelector)Target.Last;

    private Selector Target => Chain.Last.Relation.Target;

    internal TypeTarget<TSelector> Repeat(Operation operation, TSelector selector)
    {
        if(Target.IsLimited)
        {
            Chain.Change(evaluator => evaluator.With(evaluator.Relation.Target.Repeat(operation, selector)));
        }
        else
        {
            Chain.Repeat(operation, Chain.Last.With(selector));
        }
        return this;
    }
}
