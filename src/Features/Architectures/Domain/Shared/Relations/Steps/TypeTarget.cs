using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget: Chain<TypeTarget, TypeContext>
{
    private readonly TypeRule typeRule;
    private readonly Func<Relation, RelationEvaluator> create;
    private Func<Evaluator<TypeContext>> evaluator;
    private Selector? limit;

    internal TypeTarget(TypeRule typeRule, Func<Relation, RelationEvaluator> create, Selector target)
    {
        this.typeRule = typeRule;
        this.create = create;
        evaluator = () => Evaluator(target);
        typeRule.Evaluator = evaluator();
    }

    internal TypeTarget Limit(Selector selector)
    {
        limit = limit?.Limit(selector) ?? selector;
        return Update();
    }

    private protected override TypeTarget Repeat<T>(Operation operation, Trait<TypeContext>? trait)
    {
        if(limit is not null)
        {
            limit = limit.Repeat(operation, typeof(T), trait);
            return Update();
        }
        Func<Evaluator<TypeContext>> before = evaluator;
        evaluator = () => before().Join(operation, Evaluator(new OfConcept(typeof(T), trait)));
        return Update();
    }

    private TypeTarget Update()
    {
        typeRule.Evaluator = evaluator();
        return this;
    }

    private RelationEvaluator Evaluator(Selector target)
    {
        return create(new Relation(typeRule.Selector, target.Limit(limit)));
    }
}
