using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Placements.Steps;
using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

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

    private Placement(Placement parent, Concept concept, bool group, Trait<PlaceContext>? trait) : this(parent.ruleBook)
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
        return parent!.Child(new TConcept(), false, trait);
    }

    public PlaceSubject For<TConcept>() where TConcept : Concept
    {
        return new PlaceSubject(ruleBook.Add(new FolderRule(typeof(TConcept))));
    }

    internal bool Resolves(Type concept, INamedTypeSymbol namedTypeSymbol)
    {
        return children.Any(child => child.Concept is IConceptResolver conceptResolver && conceptResolver.GetType() == concept && conceptResolver.Resolve(namedTypeSymbol));
    }

    internal bool Accepts(INamedTypeSymbol namedTypeSymbol)
    {
        Has[] contents = ruleBook.Of<FolderRule>()
            .Where(folderRule => folderRule.Selects(this))
            .SelectMany(folderRule => folderRule.Evaluator?.Required() ?? [])
            .OfType<Has>()
            .ToArray();
        return contents.Length == 0 || contents.Any(has => has.Selects(this, namedTypeSymbol));
    }

    private Placement Child(Concept concept, bool group, Trait<PlaceContext>? trait)
    {
        Placement child = new(this, concept, group, trait);
        children.Add(child);
        child.AddRules();
        return child;
    }

    private void AddRules()
    {
        foreach(Trait<PlaceContext> trait in Trait?.Parts(Operation.And) ?? [])
        {
            bool counts = trait.Includes<CountTrait>();
            ruleBook.Add(new PlaceRule(context => context.Placement == this && (!counts || context.IsFolder != Group), new Are<PlaceContext>(trait)));
        }
        if(Concept!.Options().NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(context => context.Placement == this, new NameEndsWith(suffix)));
        }
    }
}
