using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public sealed class PlaceRule: ConceptRule<PlaceContext>
{
    private readonly Type concept;
    private readonly Func<Placement, bool> selects;

    internal PlaceRule(Type concept, Own? own) : this(concept, placement => !placement.IsReplaced && (own is null ? placement.Reach.Contains(concept) : placement.Type == concept))
    {
        Subject = own is null ? concept.Name : $"{concept.Name}({nameof(Own)})";
    }

    internal PlaceRule(Placement placement, Evaluator<PlaceContext> evaluator) : this(placement.Type!, other => other == placement)
    {
        Evaluator = evaluator;
    }

    private PlaceRule(Type concept, Func<Placement, bool> selects)
    {
        this.concept = concept;
        this.selects = selects;
    }

    internal override string? Subject
    {
        get;
    }

    private protected override IReadOnlyList<Type> Concepts => [concept];

    internal bool Selects(Placement placement)
    {
        return selects(placement);
    }

    internal bool Covers(Placement placement)
    {
        return Selects(placement) && !SameTopic.OfType<PlaceRule>().Any(other => placement.Reach.Replaces(other.concept, concept) && other.Selects(placement));
    }

    private protected override bool Selects(PlaceContext context)
    {
        return IsAskedOf(context) && Selects(context.Placement);
    }

    private protected override IEnumerable<Rule<PlaceContext>> Parts(Evaluator<PlaceContext> evaluator)
    {
        PlaceRule part = new(concept, selects);
        part.Evaluator = evaluator;
        return [part];
    }

    private bool IsAskedOf(PlaceContext context)
    {
        if(Evaluator is AreEvaluator<PlaceContext> { IsJoined: false } are)
        {
            return !are.Trait.Includes<CountTrait>() || context.IsGroup == context.Placement.Group;
        }
        return !context.IsGroup;
    }
}
