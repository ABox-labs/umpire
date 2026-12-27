using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations;

public sealed class TypeRule: Rule<TypeContext>
{
    internal TypeRule(Selector selector)
    {
        Selector = selector;
    }

    public Selector Selector
    {
        get; internal set;
    }

    internal object Topic => Selector.Concepts.Count > 1 ? this : Evaluator switch
    {
        null or { IsJoined: true } => this,
        Are<TypeContext> { Trait: NotTrait<TypeContext> { IsJoined: false } notTrait } => notTrait.Trait,
        Are<TypeContext> are => are.Trait,
        RelationEvaluator relationEvaluator => relationEvaluator.Relation.Target.Concepts[0],
        _ => Evaluator.GetType()
    };

    internal IEnumerable<TypeRule> SameTopic
    {
        get; set;
    } = [];

    internal IEnumerable<TypeRule> Split()
    {
        Evaluator<TypeContext>[] parts = Evaluator?.Parts(Operation.And).SelectMany(Split).ToArray() ?? [];
        return parts.Length == 1 ? [this] : parts.Select(Part);
    }

    internal override bool Covers(TypeContext context)
    {
        return Selector.Selects(context, context) && !SameTopic.Any(other => other.Replaces(this, context));
    }

    private static IEnumerable<Evaluator<TypeContext>> Split(Evaluator<TypeContext> evaluator)
    {
        return evaluator is Are<TypeContext> { IsJoined: false } are ? are.Trait.Parts(Operation.And).Select(trait => are with { Trait = trait }) : [evaluator];
    }

    private TypeRule Part(Evaluator<TypeContext> evaluator)
    {
        TypeRule part = new(Selector);
        part.Evaluator = evaluator is RelationEvaluator { IsJoined: false } relationEvaluator
            ? relationEvaluator with { Relation = new Relation(part, relationEvaluator.Relation.Target) }
            : evaluator;
        return part;
    }

    private bool Replaces(TypeRule rule, TypeContext context)
    {
        return context.Place.Placement.Reach.Replaces(Selector.Concepts[0], rule.Selector.Concepts[0]) && Selector.Selects(context, context);
    }
}
