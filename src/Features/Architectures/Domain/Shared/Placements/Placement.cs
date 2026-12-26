using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Rules;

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

    private Placement(Placement parent, Concept concept, bool group, Evaluator<PlaceContext>[] evaluators) : this(parent.ruleBook)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Evaluators = evaluators;
    }

    public Concept? Concept
    {
        get;
    }

    public bool Group
    {
        get;
    }

    public IReadOnlyList<Evaluator<PlaceContext>> Evaluators { get; } = [];

    public IReadOnlyList<Placement> Children => children;

    public Placement Add<TConcept>(params Evaluator<PlaceContext>[] evaluators) where TConcept : Concept, new()
    {
        return Child(new TConcept(), false, evaluators);
    }

    public Placement AddGroup<TConcept>(params Evaluator<PlaceContext>[] evaluators) where TConcept : Concept, new()
    {
        return Child(new TConcept(), true, evaluators);
    }

    public Placement And<TConcept>(params Evaluator<PlaceContext>[] evaluators) where TConcept : Concept, new()
    {
        return parent!.Add<TConcept>(evaluators);
    }

    private Placement Child(Concept concept, bool group, Evaluator<PlaceContext>[] evaluators)
    {
        Placement child = new(this, concept, group, evaluators);
        children.Add(child);
        child.AddRules();
        return child;
    }

    private void AddRules()
    {
        foreach(Evaluator<PlaceContext> evaluator in Evaluators)
        {
            ruleBook.Add(new PlaceRule(this, evaluator));
        }
        if(Concept!.Options().NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(this, new NameEndsWith(suffix)));
        }
    }
}
