using ABox.Umpire.Architectures.Relations.Selectors;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class TargetSteps
{
    public static TypeTarget Limit(this ITypeTarget target, Func<Type, Trait?, Selector> create, Type type, Trait? trait)
    {
        TypeRule typeRule = target.TypeRule;
        typeRule.Limit = create(type, trait).After(typeRule.Limit);
        return new TypeTarget(typeRule, (operation, other, limit) => typeRule.Limit = typeRule.Limit.Add(operation, create(other, limit)));
    }

    public static TypeTarget<TValue> Limit<TValue>(this ITypeTarget target, Func<TValue, Selector> create, TValue value)
    {
        TypeRule typeRule = target.TypeRule;
        typeRule.Limit = create(value).After(typeRule.Limit);
        return new TypeTarget<TValue>(typeRule, (operation, other) => typeRule.Limit = typeRule.Limit.Add(operation, create(other)));
    }
}
