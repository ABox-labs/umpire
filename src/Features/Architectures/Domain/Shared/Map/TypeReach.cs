using ABox.Umpire.Architectures.Placements;

namespace ABox.Umpire.Architectures.Map;

internal sealed class TypeReach
{
    private readonly Reach place;
    private readonly Placement[] placements;
    private readonly Type[] concepts;

    public TypeReach(Reach place, IEnumerable<Placement> resolving)
    {
        this.place = place;
        placements = resolving.ToArray();
        concepts = placements.SelectMany(placement => placement.Concepts).Distinct().Where(concept => !IsIgnored(concept)).ToArray();
        Key = string.Join(',', concepts.Select(concept => concept.FullName));
    }

    public string Key
    {
        get;
    }

    public bool Contains(Type concept)
    {
        return concepts.Contains(concept) || place.Contains(concept);
    }

    public bool Replaces(Type near, Type far)
    {
        return Contains(far)
            && (!place.Contains(far) || place.Replaces(near, far))
            && (!concepts.Contains(far) || HasReplaced(near, far));
    }

    private bool IsIgnored(Type concept)
    {
        return Children(Propagation.Ignore).Any(placement => placement.Concept!.GetType().IsChildOf(concept));
    }

    private bool HasReplaced(Type near, Type far)
    {
        return near.IsChildOf(far) && Children(Propagation.Override).Any(placement => placement.Concepts.Contains(near));
    }

    private IEnumerable<Placement> Children(Propagation parentRules)
    {
        return placements.Where(placement => placement.Options!.ParentRules == parentRules);
    }
}
