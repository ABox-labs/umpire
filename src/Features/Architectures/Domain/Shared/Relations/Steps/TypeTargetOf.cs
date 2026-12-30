using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget<TSelector>: TypeTarget where TSelector : Selector
{
    private readonly TypeRule typeRule;

    internal TypeTarget(TypeRule typeRule, Action<Operation, Type, Trait<TypeContext>?> append) : base(typeRule, append)
    {
        this.typeRule = typeRule;
    }

    internal TypeTarget<TSelector> Add(Operation operation, TSelector selector)
    {
        typeRule.Limit = typeRule.Limit!.Add(operation, selector);
        return this;
    }
}
