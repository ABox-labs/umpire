using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject<TSelector>: TypeSubject where TSelector : Selector
{
    private readonly TypeRule typeRule;

    internal TypeSubject(TypeRule typeRule, Action<Operation, Type, Trait<TypeContext>?> append) : base(typeRule, append)
    {
        this.typeRule = typeRule;
    }

    internal TypeSubject<TSelector> Add(Operation operation, TSelector selector)
    {
        typeRule.Selector = typeRule.Selector.Add(operation, selector);
        return this;
    }
}
