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

    internal object Topic => Evaluator switch
    {
        _ when Selector.Concepts.Count > 1 => this,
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
        if(parts.Length == 1)
        {
            return [this];
        }
        return parts.Select(Part);
    }

    internal override bool Covers(TypeContext context)
    {
        return Selector.Selects(context, context) && !SameTopic.Any(other => other.Replaces(this, context));
    }

    private static IEnumerable<Evaluator<TypeContext>> Split(Evaluator<TypeContext> evaluator)
    {
        if(evaluator is not Are<TypeContext> { IsJoined: false } are)
        {
            return [evaluator];
        }
        return are.Trait.Parts(Operation.And).Select(trait => are with { Trait = trait });
    }

    private TypeRule Part(Evaluator<TypeContext> evaluator)
    {
        TypeRule part = new(Selector)
        {
            Evaluator = evaluator
        };
        if(evaluator is RelationEvaluator { IsJoined: false } relationEvaluator)
        {
            part.Evaluator = relationEvaluator with { Relation = new Relation(part, relationEvaluator.Relation.Target) };
        }
        return part;
    }

    private bool Replaces(TypeRule rule, TypeContext context)
    {
        return context.Place.Placement.Reach.Replaces(Selector.Concepts[0], rule.Selector.Concepts[0]) && Selector.Selects(context, context);
    }
}
