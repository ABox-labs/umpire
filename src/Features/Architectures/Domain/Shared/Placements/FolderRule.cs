using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public sealed class FolderRule: ConceptRule<PlaceContext>
{
    private readonly Type concept;
    private readonly Own? own;

    internal FolderRule(Type concept, Own? own)
    {
        this.concept = concept;
        this.own = own;
    }

    private protected override IReadOnlyList<Type> Concepts => [concept];

    internal bool Selects(Placement placement)
    {
        if(own is not null)
        {
            return placement.Concept?.GetType() == concept;
        }
        return placement.Reach.Contains(concept);
    }

    internal bool Describes(Placement placement)
    {
        return Selects(placement) && placement.Reach.ContainsOwn(concept);
    }

    private protected override bool Selects(PlaceContext context)
    {
        return context.IsFolder && Selects(context.Placement);
    }

    private protected override IEnumerable<Rule<PlaceContext>> Parts(Evaluator<PlaceContext> evaluator)
    {
        FolderRule part = new(concept, own);
        part.Evaluator = evaluator;
        return [part];
    }
}
