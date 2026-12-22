using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements;

public sealed class Placement
{
    private readonly List<Placement> children = new();

    internal Placement()
    {
    }

    private Placement(Concept concept)
    {
        Concept = concept;
    }

    public Concept? Concept
    {
        get;
    }

    public IReadOnlyList<Placement> Children => children;

    public Placement Add<TConcept>() where TConcept : Concept, new()
    {
        Placement child = new(new TConcept());
        children.Add(child);
        return child;
    }
}
