
namespace ABox.Umpire.Architectures.Placements;

internal sealed class Reach
{
    private readonly Placement placement;
    private readonly Origin[] all;
    private readonly Origin[] permitted;

    public Reach(Placement placement, Placement? outer)
    {
        this.placement = placement;
        all = [.. Own(), .. All(outer)];
        permitted = [.. Own(), .. Permitted(outer)];
    }

    public bool Contains(Type concept, bool includesNested)
    {
        return (includesNested ? all : permitted).Any(origin => origin.Concept == concept);
    }

    public bool Replaces(Type near, Type far)
    {
        int position = Position(near);
        return position >= 0 && position < Position(far) && Between(all[position].Placement, all[Position(far)].Placement) == Propagation.Override;
    }

    private static Propagation Between(Placement near, Placement far)
    {
        return near == far ? near.Options!.ParentRules : near.Options!.OuterRules;
    }

    private int Position(Type concept)
    {
        return Array.FindIndex(all, origin => origin.Concept == concept);
    }

    private IEnumerable<Origin> Own()
    {
        IEnumerable<Type> concepts = placement.Options?.ParentRules == Propagation.Ignore ? placement.Concepts.Take(1) : placement.Concepts;
        return concepts.Select(concept => new Origin(concept, placement));
    }

    private Origin[] All(Placement? outer)
    {
        return outer is null || placement.Concept is IConceptResolver ? [] : outer.Reach.all;
    }

    private Origin[] Permitted(Placement? outer)
    {
        if(outer is null || placement.Concept is IConceptResolver || outer.Options?.ApplyRulesToNested == false || placement.Options!.OuterRules == Propagation.Ignore)
        {
            return [];
        }
        return outer.Reach.permitted;
    }
}
