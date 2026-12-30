using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

internal static class TargetSteps
{
    internal static TypeTarget Limit(this ITypeTarget target, Func<Type, Trait<TypeContext>?, Selector> create, Type type, Trait<TypeContext>? trait)
    {
        TypeRule typeRule = target.TypeRule;
        typeRule.Limit = create(type, trait).After(typeRule.Limit);
        return new TypeTarget(typeRule, (operation, other, limit) => typeRule.Limit = typeRule.Limit.Add(operation, create(other, limit)));
    }

    internal static TypeTarget<TValue> Limit<TValue>(this ITypeTarget target, Func<TValue, Selector> create, TValue value)
    {
        TypeRule typeRule = target.TypeRule;
        typeRule.Limit = create(value).After(typeRule.Limit);
        return new TypeTarget<TValue>(typeRule, (operation, other) => typeRule.Limit = typeRule.Limit.Add(operation, create(other)));
    }
}
