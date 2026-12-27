using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject: LogicChain<TypeSubject, TypeContext>
{
    private readonly TypeRule typeRule;
    private readonly Selection subject;

    internal TypeSubject(TypeRule typeRule, Selection subject)
    {
        this.typeRule = typeRule;
        this.subject = subject;
    }

    internal TypeSubject Limit(Func<Type, IReadOnlyList<Trait<TypeContext>>, Selector> create, Type concept, IReadOnlyList<Trait<TypeContext>> traits)
    {
        subject.Add(create, concept, traits);
        return this;
    }

    internal void Then(Evaluator<TypeContext> evaluator)
    {
        typeRule.Evaluator = evaluator;
    }

    internal TypeTarget Then(Func<Relation, RelationEvaluator> create, Type concept, IReadOnlyList<Trait<TypeContext>> traits)
    {
        return new TypeTarget(typeRule, subject, create, new OfConcept(concept, traits));
    }

    private protected override TypeSubject Repeat<TConcept>(Operation operation, Trait<TypeContext>[] traits)
    {
        subject.Repeat(operation, typeof(TConcept), traits);
        return this;
    }
}
