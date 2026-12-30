using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject<TSelector>: TypeSubject where TSelector : Selector
{
    internal TypeSubject(TypeRule typeRule) : base(typeRule)
    {
    }

    internal TSelector Last => (TSelector)TypeRule.Selector.Last;

    internal TypeSubject<TSelector> Repeat(Operation operation, TSelector selector)
    {
        TypeRule.Selector = TypeRule.Selector.Repeat(operation, selector);
        return this;
    }
}
