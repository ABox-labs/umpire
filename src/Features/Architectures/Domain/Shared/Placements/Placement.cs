using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Placements;

public sealed class Placement: Chain<Placement, PlaceContext>
{
    private readonly List<Placement> children = new();
    private readonly Placement? parent;
    private readonly RuleBook ruleBook;

    internal Placement(RuleBook ruleBook)
    {
        this.ruleBook = ruleBook;
    }

    private Placement(Placement parent, Concept concept, bool group, Trait<PlaceContext>[] traits) : this(parent.ruleBook)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Traits = traits;
    }

    public Concept? Concept
    {
        get;
    }

    public bool Group
    {
        get;
    }

    public IReadOnlyList<Trait<PlaceContext>> Traits { get; } = [];

    public IReadOnlyList<Placement> Children => children;

    public Placement Add<TConcept>(params Trait<PlaceContext>[] traits) where TConcept : Concept, new()
    {
        return Child(new TConcept(), false, traits);
    }

    public Placement AddGroup<TConcept>(params Trait<PlaceContext>[] traits) where TConcept : Concept, new()
    {
        return Child(new TConcept(), true, traits);
    }

    private protected override Placement Repeat<TConcept>(Operation operation, Trait<PlaceContext>[] traits)
    {
        return parent!.Add<TConcept>(traits);
    }

    private Placement Child(Concept concept, bool group, Trait<PlaceContext>[] traits)
    {
        Placement child = new(this, concept, group, traits);
        children.Add(child);
        child.AddRules();
        return child;
    }

    private void AddRules()
    {
        ruleBook.Add(new PlaceRule(this, new Are<PlaceContext>(Traits)));
        if(Concept!.Options().NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(this, new NameEndsWith(suffix)));
        }
    }
}
