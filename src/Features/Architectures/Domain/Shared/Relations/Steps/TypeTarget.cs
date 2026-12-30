using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public partial class TypeTarget: Chain<TypeTarget, TypeContext>
{
    private readonly TypeRule typeRule;
    private readonly Func<Relation, RelationEvaluator> relate;
    private Func<Type, Trait<TypeContext>?, Selector> create = (type, trait) => new OfConceptSelector(type, trait);

    internal TypeTarget(TypeRule typeRule, Func<Relation, RelationEvaluator> relate)
    {
        this.typeRule = typeRule;
        this.relate = relate;
    }

    internal TypeTarget Limit(Func<Type, Trait<TypeContext>?, Selector> create, Type type, Trait<TypeContext>? trait)
    {
        this.create = create;
        typeRule.Limit = create(type, trait).After(typeRule.Limit);
        return this;
    }

    internal TypeTarget<TSelector> Limit<TSelector>(TSelector selector) where TSelector : Selector
    {
        typeRule.Limit = selector.After(typeRule.Limit);
        return new TypeTarget<TSelector>(typeRule, relate);
    }

    internal RelationEvaluator Evaluator(Type type, Trait<TypeContext>? trait)
    {
        return relate(new Relation(typeRule, new OfConceptSelector(type, trait)));
    }

    private protected void Join(Operation operation, Selector selector)
    {
        typeRule.Limit = typeRule.Limit!.Add(operation, selector);
    }

    private protected override TypeTarget Add(Operation operation, Type type, Trait<TypeContext>? trait)
    {
        if(typeRule.Limit is null)
        {
            typeRule.Evaluator = typeRule.Evaluator!.Join(operation, Evaluator(type, trait));
        }
        else
        {
            Join(operation, create(type, trait));
        }
        return this;
    }
}
