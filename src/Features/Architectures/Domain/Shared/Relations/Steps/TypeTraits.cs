using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTraits
{
    private readonly TypeRule typeRule;
    private readonly Func<Trait<TypeContext>, Evaluator<TypeContext>> create;

    internal TypeTraits(TypeRule typeRule, Func<Trait<TypeContext>, Evaluator<TypeContext>> create, Trait<TypeContext> trait)
    {
        this.typeRule = typeRule;
        this.create = create;
        typeRule.Evaluator = create(trait);
    }

    public TypeTraits And(Trait<TypeContext> trait)
    {
        return Repeat(Operation.And, trait);
    }

    public TypeTraits Or(Trait<TypeContext> trait)
    {
        return Repeat(Operation.Or, trait);
    }

    public TypeTraits Nor(Trait<TypeContext> trait)
    {
        return Repeat(Operation.Nor, trait);
    }

    private TypeTraits Repeat(Operation operation, Trait<TypeContext> trait)
    {
        typeRule.Evaluator = typeRule.Evaluator!.Join(operation, create(trait));
        return this;
    }
}
