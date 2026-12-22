using Umpire.Definition.Concepts;
using Umpire.Definition.Rules;
using Umpire.Definition.Rules.Descriptors;
using Umpire.Definition.Traits;

namespace Umpire.Definition.Placements;

public sealed class Placement
{
    private readonly List<Placement> children = new();
    private readonly Placement? parent;

    internal Placement()
    {
    }

    private Placement(Placement parent, Concept concept, bool group, Trait<PlaceContext>? trait)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Trait = trait;
    }

    public Concept? Concept
    {
        get;
    }

    public bool Group
    {
        get;
    }

    public Trait<PlaceContext>? Trait
    {
        get;
    }

    public IReadOnlyList<Placement> Children => children;

    public Placement Add<TConcept>(Trait<PlaceContext>? trait = null) where TConcept : Concept, new()
    {
        return Child(new TConcept(), false, trait);
    }

    public Placement AddGroup<TConcept>(Trait<PlaceContext>? trait = null) where TConcept : Concept, new()
    {
        return Child(new TConcept(), true, trait);
    }

    public Placement And<TConcept>(Trait<PlaceContext>? trait = null) where TConcept : Concept, new()
    {
        return parent!.Add<TConcept>(trait);
    }

    internal IEnumerable<Descriptor> Descriptors()
    {
        foreach(Placement child in children)
        {
            Type concept = child.Concept!.GetType();
            foreach(Descriptor descriptor in child.Concept.Options().Descriptors(concept))
            {
                yield return descriptor;
            }
            if(child.Trait is not null)
            {
                yield return new Fits(concept, child);
            }
            foreach(Descriptor descriptor in child.Descriptors())
            {
                yield return descriptor;
            }
        }
    }

    private Placement Child(Concept concept, bool group, Trait<PlaceContext>? trait)
    {
        Placement child = new(this, concept, group, trait);
        children.Add(child);
        return child;
    }
}
