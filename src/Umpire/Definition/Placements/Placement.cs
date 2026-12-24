using ABox.Umpire.Definition.Concepts;
using ABox.Umpire.Definition.Conditions;
using ABox.Umpire.Definition.Placements.Traits;
using ABox.Umpire.Definition.Rules;
using ABox.Umpire.Definition.Rules.Traits;
using ABox.Umpire.Definition.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Placements;

public sealed class Placement
{
    private readonly List<Placement> children = new();
    private readonly Placement? parent;

    internal Placement()
    {
    }

    private Placement(Placement parent, Concept concept, bool group, Condition<PlaceContext>? condition)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Condition = condition;
    }

    public Concept? Concept
    {
        get;
    }

    public bool Group
    {
        get;
    }

    public Condition<PlaceContext>? Condition
    {
        get;
    }

    public IReadOnlyList<Placement> Children => children;

    internal bool HasRuleForUnplacedTypes => Condition is not null && Condition.Parts().Any(part => part is Exclusive or Open);

    public Placement Add<TConcept>(Condition<PlaceContext>? condition = null) where TConcept : Concept, new()
    {
        return Child(new TConcept(), false, condition);
    }

    public Placement AddGroup<TConcept>(Condition<PlaceContext>? condition = null) where TConcept : Concept, new()
    {
        return Child(new TConcept(), true, condition);
    }

    public Placement And<TConcept>(Condition<PlaceContext>? condition = null) where TConcept : Concept, new()
    {
        return parent!.Add<TConcept>(condition);
    }

    internal IEnumerable<Diagnostic> Check(PlaceContext placeContext)
    {
        return Traits(placeContext).Concat(Names(placeContext));
    }

    private IEnumerable<Diagnostic> Traits(PlaceContext placeContext)
    {
        return Condition is null ? [] : new Requirement<PlaceContext>(Condition).Check(placeContext);
    }

    private IEnumerable<Diagnostic> Names(PlaceContext placeContext)
    {
        string? suffix = Concept!.Options().NameEndsWith;
        return suffix is null ? [] : placeContext.TypeContexts.SelectMany(new Requirement<TypeContext>(new NameEndsWith(suffix)).Check);
    }

    private Placement Child(Concept concept, bool group, Condition<PlaceContext>? condition)
    {
        Placement child = new(this, concept, group, condition);
        children.Add(child);
        return child;
    }
}
