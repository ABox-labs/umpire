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
    private readonly ArchitectureOptions architectureOptions;

    internal Placement(RuleBook ruleBook, ArchitectureOptions architectureOptions)
    {
        this.ruleBook = ruleBook;
        this.architectureOptions = architectureOptions;
        Reach = new Reach(this, null);
    }

    private Placement(Placement parent, ConceptBase concept, bool group, Trait<PlaceContext>? trait) : this(parent.ruleBook, parent.architectureOptions)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Trait = trait;
        Options = concept.Options(architectureOptions);
        Concepts = Bases(concept.GetType()).ToArray();
        Reach = new Reach(this, parent);
    }

    public ConceptBase? Concept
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

    internal ConceptOptions? Options
    {
        get;
    }

    internal Type[] Concepts
    {
        get;
    } = [];

    internal Reach Reach
    {
        get;
    }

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

    public PlaceSubject For<TConcept>(Own? own = null) where TConcept : Concept
    {
        return new PlaceSubject(ruleBook.Add(new PlaceRule(typeof(TConcept), own)));
    }

    internal void AddTypeConcepts(IEnumerable<TypeConcept> typeConcepts)
    {
        foreach(TypeConcept typeConcept in typeConcepts)
        {
            Child(typeConcept, false, null);
        }
    }

    internal bool Resolves(Type concept, INamedTypeSymbol namedTypeSymbol)
    {
        return Resolving(namedTypeSymbol).Any(child => child.Concept!.GetType() == concept);
    }

    internal bool Accepts(INamedTypeSymbol namedTypeSymbol)
    {
        return !Is<Closed>()
            || Contents().Any(has => has.Selects(this, namedTypeSymbol));
    }

    internal bool Is<TTrait>() where TTrait : Trait<PlaceContext>
    {
        return ruleBook.Of<PlaceRule>()
            .Where(placeRule => placeRule.Covers(this))
            .SelectMany(placeRule => placeRule.Evaluator?.Required() ?? [])
            .OfType<Are<PlaceContext>>()
            .Any(are => are.Trait.Includes<TTrait>());
    }

    internal IEnumerable<Placement> Resolving(INamedTypeSymbol namedTypeSymbol)
    {
        return parent is not null
            ? parent.Resolving(namedTypeSymbol)
            : children.Where(child => child.Concept is TypeConcept typeConcept && typeConcept.Resolve(namedTypeSymbol));
    }

    private IEnumerable<Has> Contents()
    {
        return ruleBook.Of<PlaceRule>()
            .Where(placeRule => placeRule.Selects(this))
            .SelectMany(placeRule => placeRule.Evaluator?.Required() ?? [])
            .OfType<Has>();
    }

    private static IEnumerable<Type> Bases(Type concept)
    {
        for(Type type = concept; type != typeof(Concept) && type != typeof(TypeConcept); type = type.BaseType!)
        {
            yield return type;
        }
    }

    private Placement Child(ConceptBase concept, bool group, Trait<PlaceContext>? trait)
    {
        Placement child = new(this, concept, group, trait);
        children.Add(child);
        child.AddRules();
        return child;
    }

    private void AddRules()
    {
        if(Trait is not null)
        {
            ruleBook.Add(new PlaceRule(this, new Are<PlaceContext>(Trait)));
        }
        if(Options!.NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(this, new NameEndsWith(suffix)));
        }
    }
}
