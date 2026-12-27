namespace ABox.Umpire.Architectures.Placements;

internal sealed class TypeReach(Placement place, Placement[] concepts)
{
    private readonly bool isClosed = concepts.Any(concept => concept.Options!.OuterRules == Propagation.Ignore);

    public string Key { get; } = string.Join(',', concepts.Select(concept => concept.Concept!.GetType().FullName));

    public bool Contains(Type concept)
    {
        return Reaching(concept).Any() || (!isClosed && place.Reach.Contains(concept));
    }

    public bool Replaces(Type near, Type far)
    {
        Placement[] nearest = Reaching(near).ToArray();
        if(nearest.Length == 0)
        {
            return !isClosed && !Reaching(far).Any() && place.Reach.Replaces(near, far);
        }
        if(Reaching(far).Any())
        {
            return nearest.Any(concept => concept.Options!.ParentRules == Propagation.Override && (concept.Reach.Replaces(near, far) || Reaching(far).Any(other => IsChild(concept, other))));
        }
        return nearest.Any(concept => concept.Options!.OuterRules == Propagation.Override);
    }

    private IEnumerable<Placement> Reaching(Type concept)
    {
        return concepts.Where(placement => placement.Reach.Contains(concept) && !concepts.Any(child => IsChild(child, placement) && child.Options!.ParentRules == Propagation.Ignore));
    }

    private static bool IsChild(Placement child, Placement parent)
    {
        return child.Concept!.IsChildOf(parent.Concept!);
    }
}
