using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeTarget: LogicChain<TypeTarget, TypeContext>
{
    private readonly TypeRule typeRule;
    private readonly Selection subject;
    private readonly Selection limits = new();
    private readonly Func<Relation, RelationEvaluator> create;

    internal TypeTarget(TypeRule typeRule, Selection subject, Func<Relation, RelationEvaluator> create, Selector target)
    {
        this.typeRule = typeRule;
        this.subject = subject;
        this.create = create;
        typeRule.Evaluator = Evaluator(target);
    }

    internal TypeTarget Limit(Func<Type, IReadOnlyList<Trait<TypeContext>>, Selector> create, Type concept, IReadOnlyList<Trait<TypeContext>> traits)
    {
        limits.Add(create, concept, traits);
        return this;
    }

    private protected override TypeTarget Repeat<TConcept>(Operation operation, Trait<TypeContext>[] traits)
    {
        if(limits.IsEmpty)
        {
            typeRule.Evaluator = typeRule.Evaluator!.Join(operation, Evaluator(new OfConcept(typeof(TConcept), traits)));
            return this;
        }
        limits.Repeat(operation, typeof(TConcept), traits);
        return this;
    }

    private RelationEvaluator Evaluator(Selector target)
    {
        return create(new Relation(subject, target, limits));
    }
}
