using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject<TSelector>: TypeSubject where TSelector : Selector
{
    internal TypeSubject(TypeRule typeRule, Func<Type, Trait<TypeContext>?, Selector> create) : base(typeRule, create)
    {
    }

    internal TypeSubject<TSelector> Add(Operation operation, TSelector selector)
    {
        Join(operation, selector);
        return this;
    }
}
