using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget<TSelector>: TypeTarget where TSelector : Selector
{
    internal TypeTarget(TypeRule typeRule, Func<Relation, RelationEvaluator> relate) : base(typeRule, relate)
    {
    }

    internal TypeTarget<TSelector> Add(Operation operation, TSelector selector)
    {
        Join(operation, selector);
        return this;
    }
}
