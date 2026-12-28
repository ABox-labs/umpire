namespace ABox.Umpire.Architectures.Placements;

internal sealed class TypeReach
{
    private readonly Reach folder;
    private readonly Placement[] placements;
    private readonly Type[] concepts;

    public TypeReach(Reach folder, IEnumerable<Placement> resolving)
    {
        this.folder = folder;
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
        return concepts.Contains(concept) || folder.Contains(concept);
    }

    public bool Replaces(Type near, Type far)
    {
        return Contains(far)
            && (!folder.Contains(far) || folder.Replaces(near, far))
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
