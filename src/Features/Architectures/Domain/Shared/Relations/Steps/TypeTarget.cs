using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public partial class TypeTarget: Chain<TypeTarget, TypeContext>
{
    private readonly TypeRule typeRule;

    internal TypeTarget(TypeRule typeRule, Action<Operation, Type, Trait<TypeContext>?> append) : base(append)
    {
        this.typeRule = typeRule;
    }

    internal TypeTarget Limit(Func<Type, Trait<TypeContext>?, Selector> create, Type type, Trait<TypeContext>? trait)
    {
        typeRule.Limit = create(type, trait).After(typeRule.Limit);
        Append = (operation, other, limit) => typeRule.Limit = typeRule.Limit.Add(operation, create(other, limit));
        return this;
    }

    internal TypeTarget<TValue> Limit<TValue>(Func<TValue, Selector> create, TValue value)
    {
        typeRule.Limit = create(value).After(typeRule.Limit);
        return new TypeTarget<TValue>(
            typeRule,
            (operation, type, trait) => typeRule.Limit = typeRule.Limit.Add(operation, new OfConceptSelector(type, trait)),
            (operation, other) => typeRule.Limit = typeRule.Limit.Add(operation, create(other)));
    }
}
