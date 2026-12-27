using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Placements.Steps;
using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed class Placement: Chain<Placement, PlaceContext, Concept>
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
        Traits = traits.SelectMany(trait => trait.Parts()).ToArray();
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
            .SelectMany(folderRule => folderRule.Evaluator?.Parts() ?? [])
            .OfType<Has>()
            .ToArray();
        return contents.Length == 0 || contents.Any(has => has.Selects(this, namedTypeSymbol));
    }

    private protected override Placement Repeat<T>(Operation operation, Trait<PlaceContext>[] traits)
    {
        return parent!.Child(Activator.CreateInstance<T>(), false, traits);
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
        ILookup<bool, Trait<PlaceContext>> traits = Traits.ToLookup(trait => trait.Includes<CountTrait>());
        ruleBook.Add(new PlaceRule(context => context.Placement == this && context.IsFolder != Group, new Are<PlaceContext>(traits[true].ToArray())));
        ruleBook.Add(new PlaceRule(context => context.Placement == this, new Are<PlaceContext>(traits[false].ToArray())));
        if(Concept!.Options().NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(context => context.Placement == this, new NameEndsWith(suffix)));
        }
    }
}
