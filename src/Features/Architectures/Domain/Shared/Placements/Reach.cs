namespace ABox.Umpire.Architectures.Placements;

internal sealed class Reach
{
    private readonly Placement placement;
    private readonly Origin[] origins;

    public Reach(Placement placement, Placement? outer)
    {
        this.placement = placement;
        origins = [.. Own(), .. Outer(outer)];
    }

    public bool Contains(Type concept)
    {
        return Position(concept) >= 0;
    }

    public bool ContainsOwn(Type concept)
    {
        return origins.Contains(new Origin(concept, placement));
    }

    public bool Replaces(Type near, Type far)
    {
        int position = Position(near);
        return position >= 0 && position < Position(far) && Between(origins[position].Placement, origins[Position(far)].Placement) == Propagation.Override;
    }

    private static Propagation Between(Placement near, Placement far)
    {
        return near == far ? near.Options!.ParentRules : near.Options!.OuterRules;
    }

    private int Position(Type concept)
    {
        return Array.FindIndex(origins, origin => origin.Concept == concept);
    }

    private IEnumerable<Origin> Own()
    {
        IEnumerable<Type> concepts = placement.Options?.ParentRules == Propagation.Ignore ? placement.Concepts.Take(1) : placement.Concepts;
        return concepts.Select(concept => new Origin(concept, placement));
    }

    private Origin[] Outer(Placement? outer)
    {
        if(outer is null || placement.Concept is IConceptResolver || outer.Options?.ApplyRulesToNested == false || placement.Options!.OuterRules == Propagation.Ignore)
        {
            return [];
        }
        return outer.Reach.origins;
    }
}
