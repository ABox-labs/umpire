using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements;

public sealed class Placement
{
    private readonly List<Placement> children = new List<Placement>();

    internal Placement()
    {
    }

    private Placement(Type type)
    {
        Type = type;
    }

    public Type? Type
    {
        get;
    }

    public IReadOnlyList<Placement> Children => children;

    public Placement Add<TConcept>() where TConcept : Concept
    {
        Placement child = new Placement(typeof(TConcept));
        children.Add(child);
        return child;
    }
}
