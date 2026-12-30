using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class SubjectSteps
{
    public static EvaluatorStep<TEvaluator, TypeContext> Then<TEvaluator>(this ITypeSubject subject, TEvaluator evaluator) where TEvaluator : Evaluator<TypeContext>
    {
        subject.TypeRule.Evaluator = evaluator;
        return new EvaluatorStep<TEvaluator, TypeContext>(subject.TypeRule);
    }

    internal static ValueStep<TValue, TypeContext> Then<TValue>(this ITypeSubject subject, Func<TValue, Evaluator<TypeContext>> create, TValue value)
    {
        subject.TypeRule.Evaluator = create(value);
        return new ValueStep<TValue, TypeContext>(subject.TypeRule, create);
    }

    internal static Target<TEvaluator, TypeContext> Then<TEvaluator>(this ITypeSubject subject, Func<Type, Trait<TypeContext>?, TEvaluator> create, Type type, Trait<TypeContext>? trait) where TEvaluator : Evaluator<TypeContext>
    {
        subject.TypeRule.Evaluator = create(type, trait);
        return new Target<TEvaluator, TypeContext>(subject.TypeRule, create);
    }

    internal static TypeTarget Then(this ITypeSubject subject, Func<Relation, RelationEvaluator> relate, Type type, Trait<TypeContext>? trait)
    {
        TypeRule typeRule = subject.TypeRule;
        typeRule.Evaluator = Relate(type, trait);
        return new TypeTarget(typeRule, (operation, other, limit) => typeRule.Evaluator = typeRule.Evaluator.Join(operation, Relate(other, limit)));

        RelationEvaluator Relate(Type target, Trait<TypeContext>? limit)
        {
            return relate(new Relation(typeRule, new OfConceptSelector(target, limit)));
        }
    }

    internal static TypeSubject Limit(this ITypeSubject subject, Func<Type, Trait<TypeContext>?, Selector> create, Type type, Trait<TypeContext>? trait)
    {
        TypeRule typeRule = subject.TypeRule;
        typeRule.Selector = typeRule.Selector.Limit(create(type, trait));
        return new TypeSubject(typeRule, (operation, other, limit) => typeRule.Selector = typeRule.Selector.Add(operation, create(other, limit)));
    }

    internal static TypeSubject<TValue> Limit<TValue>(this ITypeSubject subject, Func<TValue, Selector> create, TValue value)
    {
        TypeRule typeRule = subject.TypeRule;
        typeRule.Selector = typeRule.Selector.Limit(create(value));
        return new TypeSubject<TValue>(typeRule, (operation, other) => typeRule.Selector = typeRule.Selector.Add(operation, create(other)));
    }
}
