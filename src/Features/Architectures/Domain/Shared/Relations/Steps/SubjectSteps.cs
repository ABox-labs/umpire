using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public static class SubjectSteps
{
    public static EvaluatorStep<TEvaluator, TContext> Then<TEvaluator, TContext>(this ITypeSubject subject, TEvaluator evaluator) where TEvaluator : Evaluator<TContext> where TContext : IRuleContext
    {
        Rule<TContext> rule = subject.TypeRule.For<TContext>();
        rule.Evaluator = evaluator;
        return new EvaluatorStep<TEvaluator, TContext>(rule);
    }

    public static ValueStep<TValue, TContext> Then<TValue, TContext>(this ITypeSubject subject, Func<TValue, Evaluator<TContext>> create, TValue value) where TContext : IRuleContext
    {
        Rule<TContext> rule = subject.TypeRule.For<TContext>();
        rule.Evaluator = create(value);
        return new ValueStep<TValue, TContext>(rule, create);
    }

    public static Target<TEvaluator, TContext> Then<TEvaluator, TContext>(this ITypeSubject subject, Func<Type, FilterTrait?, TEvaluator> create, Type type, FilterTrait? trait) where TEvaluator : Evaluator<TContext> where TContext : IRuleContext
    {
        Rule<TContext> rule = subject.TypeRule.For<TContext>();
        rule.Evaluator = create(type, trait);
        return new Target<TEvaluator, TContext>(rule, create);
    }

    internal static TypeTarget Then(this ITypeSubject subject, Func<Relation, RelationEvaluator> relate, Type type, FilterTrait? trait)
    {
        TypeRule typeRule = subject.TypeRule;
        typeRule.Evaluator = Relate(type, trait);
        return new TypeTarget(typeRule, (operation, other, limit) => typeRule.Evaluator = typeRule.Evaluator.Join(operation, Relate(other, limit)));

        RelationEvaluator Relate(Type target, FilterTrait? limit)
        {
            return relate(new Relation(typeRule, new OfConceptSelector(target, limit)));
        }
    }

    internal static CountedTarget Then(this ITypeSubject subject, Func<Relation, Count?, RelationEvaluator> relate, Type type, FilterTrait? trait)
    {
        return subject.Then(relate, type, null, trait);
    }

    internal static CountedTarget Then(this ITypeSubject subject, Func<Relation, Count?, RelationEvaluator> relate, Type type, Count? count, FilterTrait? trait)
    {
        TypeRule typeRule = subject.TypeRule;
        typeRule.Evaluator = Relate(type, count, trait);
        return new CountedTarget(typeRule, (operation, other, number, limit) => typeRule.Evaluator = typeRule.Evaluator.Join(operation, Relate(other, number, limit)));

        RelationEvaluator Relate(Type target, Count? expected, FilterTrait? limit)
        {
            return relate(new Relation(typeRule, new OfConceptSelector(target, limit)), expected);
        }
    }

    public static TypeSubject Limit(this ITypeSubject subject, Func<Type, FilterTrait?, Selector> create, Type type, FilterTrait? trait)
    {
        TypeRule typeRule = subject.TypeRule;
        typeRule.Selector = typeRule.Selector.Limit(create(type, trait));
        return new TypeSubject(typeRule, (operation, other, limit) => typeRule.Selector = typeRule.Selector.Add(operation, create(other, limit)));
    }

    public static TypeSubject<TValue> Limit<TValue>(this ITypeSubject subject, Func<TValue, Selector> create, TValue value)
    {
        TypeRule typeRule = subject.TypeRule;
        typeRule.Selector = typeRule.Selector.Limit(create(value));
        return new TypeSubject<TValue>(typeRule, (operation, other) => typeRule.Selector = typeRule.Selector.Add(operation, create(other)));
    }
}
