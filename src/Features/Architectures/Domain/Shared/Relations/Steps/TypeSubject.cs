using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public sealed class TypeSubject: Chain<TypeSubject, TypeContext>
{
    private readonly TypeRule typeRule;

    internal TypeSubject(TypeRule typeRule)
    {
        this.typeRule = typeRule;
    }

    internal string Subject => typeRule.Selector.Text;

    public void Then(Evaluator<TypeContext> evaluator)
    {
        typeRule.Evaluator = evaluator;
    }

    internal TypeSubject Limit(Selector selector)
    {
        typeRule.Selector = typeRule.Selector.Limit(selector);
        return this;
    }

    internal TypeTarget Then(Func<Relation, RelationEvaluator> create, Type type, Trait<TypeContext>? trait)
    {
        return new TypeTarget(typeRule, create, new OfConcept(type, trait));
    }

    internal ConnectionTarget Then(ConnectionEvaluator connectionEvaluator)
    {
        return new ConnectionTarget(typeRule, connectionEvaluator);
    }

    internal TypeTraits Then(Func<Trait<TypeContext>, Evaluator<TypeContext>> create, Trait<TypeContext> trait)
    {
        return new TypeTraits(typeRule, create, trait);
    }

    private protected override TypeSubject Repeat(Operation operation, Type type, Trait<TypeContext>? trait)
    {
        typeRule.Selector = typeRule.Selector.Repeat(operation, type, trait);
        return this;
    }
}
