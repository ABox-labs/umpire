using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public partial class TypeSubject: Chain<TypeSubject, TypeContext>
{
    private readonly TypeRule typeRule;
    private Func<Type, Trait<TypeContext>?, Selector> create;

    internal TypeSubject(TypeRule typeRule, Func<Type, Trait<TypeContext>?, Selector> create)
    {
        this.typeRule = typeRule;
        this.create = create;
    }

    public EvaluatorStep<TEvaluator, TypeContext> Then<TEvaluator>(TEvaluator evaluator) where TEvaluator : Evaluator<TypeContext>
    {
        typeRule.Evaluator = evaluator;
        return new EvaluatorStep<TEvaluator, TypeContext>(typeRule);
    }

    internal Target<TEvaluator, TypeContext> Then<TEvaluator>(Func<Type, Trait<TypeContext>?, TEvaluator> create, Type type, Trait<TypeContext>? trait) where TEvaluator : Evaluator<TypeContext>
    {
        typeRule.Evaluator = create(type, trait);
        return new Target<TEvaluator, TypeContext>(typeRule, create);
    }

    internal TypeTarget Then(Func<Relation, RelationEvaluator> relate, Type type, Trait<TypeContext>? trait)
    {
        TypeTarget typeTarget = new(typeRule, relate);
        typeRule.Evaluator = typeTarget.Evaluator(type, trait);
        return typeTarget;
    }

    internal TypeSubject Limit(Func<Type, Trait<TypeContext>?, Selector> create, Type type, Trait<TypeContext>? trait)
    {
        this.create = create;
        typeRule.Selector = typeRule.Selector.Limit(create(type, trait));
        return this;
    }

    internal TypeSubject<TSelector> Limit<TSelector>(TSelector selector) where TSelector : Selector
    {
        typeRule.Selector = typeRule.Selector.Limit(selector);
        return new TypeSubject<TSelector>(typeRule, create);
    }

    private protected void Join(Operation operation, Selector selector)
    {
        typeRule.Selector = typeRule.Selector.Add(operation, selector);
    }

    private protected override TypeSubject Add(Operation operation, Type type, Trait<TypeContext>? trait)
    {
        Join(operation, create(type, trait));
        return this;
    }
}
