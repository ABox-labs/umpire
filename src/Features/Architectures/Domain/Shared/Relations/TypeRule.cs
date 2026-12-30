using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class TypeRule: ConceptRule<TypeContext>
{
    internal TypeRule(Selector selector)
    {
        Selector = selector;
    }

    public Selector Selector
    {
        get; internal set;
    }

    private protected override IReadOnlyList<Type> Concepts => Selector.Concepts;

    private protected override bool Selects(TypeContext context)
    {
        return Selector.Selects(context, context) && (context.Place.Concept is not null || Selector.Names(context));
    }

    private protected override IEnumerable<Rule<TypeContext>> Parts(Evaluator<TypeContext> evaluator)
    {
        return Selector.Split().Select(selector => Part(selector, evaluator));
    }

    private TypeRule Part(Selector selector, Evaluator<TypeContext> evaluator)
    {
        TypeRule part = new(selector);
        part.Evaluator = evaluator switch
        {
            { IsJoined: true } => evaluator,
            AreEvaluator<TypeContext> are => are with { Subject = selector.Text },
            RelationEvaluator relationEvaluator => relationEvaluator with { Relation = new Relation(part, relationEvaluator.Relation.Target) },
            _ => evaluator
        };
        return part;
    }
}
