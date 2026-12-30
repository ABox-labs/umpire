using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public abstract partial class TypeSubject
{
    private protected TypeSubject(TypeRule typeRule)
    {
        TypeRule = typeRule;
    }

    private protected TypeRule TypeRule
    {
        get;
    }

    public Chain<TEvaluator, TypeContext> Then<TEvaluator>(TEvaluator evaluator) where TEvaluator : Evaluator<TypeContext>
    {
        return new Chain<TEvaluator, TypeContext>(TypeRule, evaluator);
    }

    internal TypeTarget<ConceptSelector> Relate(Func<Relation, RelationEvaluator> create, Type type, Trait<TypeContext>? trait)
    {
        return new TypeTarget<ConceptSelector>(Then(create(new Relation(TypeRule, new OfConceptSelector(type, trait)))));
    }

    internal TypeSubject<TSelector> Limit<TSelector>(TSelector selector) where TSelector : Selector
    {
        TypeRule.Selector = TypeRule.Selector.Limit(selector);
        return new TypeSubject<TSelector>(TypeRule);
    }
}
