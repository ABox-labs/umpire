using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public partial class TypeSubject: Chain<TypeSubject, TypeContext>
{
    private readonly TypeRule typeRule;

    internal TypeSubject(TypeRule typeRule, Action<Operation, Type, Trait<TypeContext>?> append) : base(append)
    {
        this.typeRule = typeRule;
    }

    public EvaluatorStep<TEvaluator, TypeContext> Then<TEvaluator>(TEvaluator evaluator) where TEvaluator : Evaluator<TypeContext>
    {
        typeRule.Evaluator = evaluator;
        return new EvaluatorStep<TEvaluator, TypeContext>(typeRule);
    }

    internal ValueStep<TValue, TypeContext> Then<TValue>(Func<TValue, Evaluator<TypeContext>> create, TValue value)
    {
        typeRule.Evaluator = create(value);
        return new ValueStep<TValue, TypeContext>(typeRule, create);
    }

    internal Target<TEvaluator, TypeContext> Then<TEvaluator>(Func<Type, Trait<TypeContext>?, TEvaluator> create, Type type, Trait<TypeContext>? trait) where TEvaluator : Evaluator<TypeContext>
    {
        typeRule.Evaluator = create(type, trait);
        return new Target<TEvaluator, TypeContext>(typeRule, create);
    }

    internal TypeTarget Then(Func<Relation, RelationEvaluator> relate, Type type, Trait<TypeContext>? trait)
    {
        typeRule.Evaluator = Relate(type, trait);
        return new TypeTarget(typeRule, (operation, other, limit) => typeRule.Evaluator = typeRule.Evaluator.Join(operation, Relate(other, limit)));

        RelationEvaluator Relate(Type target, Trait<TypeContext>? limit)
        {
            return relate(new Relation(typeRule, new OfConceptSelector(target, limit)));
        }
    }

    internal TypeSubject Limit(Func<Type, Trait<TypeContext>?, Selector> create, Type type, Trait<TypeContext>? trait)
    {
        typeRule.Selector = typeRule.Selector.Limit(create(type, trait));
        Append = (operation, other, limit) => typeRule.Selector = typeRule.Selector.Add(operation, create(other, limit));
        return this;
    }

    internal TypeSubject<TValue> Limit<TValue>(Func<TValue, Selector> create, TValue value)
    {
        typeRule.Selector = typeRule.Selector.Limit(create(value));
        return new TypeSubject<TValue>(
            typeRule,
            Append,
            (operation, other) => typeRule.Selector = typeRule.Selector.Add(operation, create(other)));
    }
}
