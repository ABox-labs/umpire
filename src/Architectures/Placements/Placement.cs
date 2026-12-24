using ABox.Umpire.Architectures.Placements.Descriptors;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Conditions;

namespace ABox.Umpire.Architectures.Placements;

public sealed class Placement
{
    private readonly List<Placement> children = new();
    private readonly Placement? parent;
    private readonly RuleBook ruleBook;

    internal Placement(RuleBook ruleBook)
    {
        this.ruleBook = ruleBook;
    }

    private Placement(Placement parent, Concept concept, bool group, Condition<PlaceContext>? condition) : this(parent.ruleBook)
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

    private Placement Child(Concept concept, bool group, Condition<PlaceContext>? condition)
    {
        Placement child = new(this, concept, group, condition);
        children.Add(child);
        child.AddRules();
        return child;
    }

    private void AddRules()
    {
        if(Condition is not null)
        {
            ruleBook.Add(new PlaceRule(this, Condition));
        }
        if(Concept!.Options().NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(this, new NameEndsWith(suffix)));
        }
    }
}
