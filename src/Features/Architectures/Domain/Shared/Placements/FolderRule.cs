using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public sealed class FolderRule: ConceptRule<PlaceContext>
{
    private readonly Type concept;
    private readonly Func<Placement, bool> selects;

    internal FolderRule(Type concept, Own? own) : this(concept, placement => own is null ? placement.Reach.Contains(concept) : placement.Concept?.GetType() == concept)
    {
        Subject = own is null ? concept.Name : $"{concept.Name}({nameof(Own)})";
    }

    internal FolderRule(Placement placement, Trait<PlaceContext> trait) : this(placement.Concept!.GetType(), other => other == placement)
    {
        Evaluator = new Are<PlaceContext>(trait);
    }

    private FolderRule(Type concept, Func<Placement, bool> selects)
    {
        this.concept = concept;
        this.selects = selects;
    }

    internal string? Subject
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
        return Selects(placement) && !SameTopic.OfType<FolderRule>().Any(other => placement.Reach.Replaces(other.concept, concept) && other.Selects(placement));
    }

    private protected override bool Selects(PlaceContext context)
    {
        return IsAskedOf(context) && Selects(context.Placement);
    }

    private protected override IEnumerable<Rule<PlaceContext>> Parts(Evaluator<PlaceContext> evaluator)
    {
        FolderRule part = new(concept, selects);
        part.Evaluator = evaluator;
        return [part];
    }

    private bool IsAskedOf(PlaceContext context)
    {
        if(Evaluator is Are<PlaceContext> { IsJoined: false } are)
        {
            return !are.Trait.Includes<CountTrait>() || context.IsFolder != context.Placement.Group;
        }
        return context.IsFolder;
    }
}
