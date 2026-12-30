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
        typeof(TConcept).RequireFolder();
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

    internal void AddMissing(IEnumerable<ConceptBase> concepts)
    {
        Type[] placed = Descendants().Select(placement => placement.Concept!.GetType()).ToArray();
        foreach(ConceptBase concept in concepts.Where(concept => !placed.Contains(concept.GetType())))
        {
            Child(concept, false, null);
        }
    }

    internal bool Selects(Type type, bool isOwn, INamedTypeSymbol namedTypeSymbol)
    {
        if(!type.IsSubclassOf(typeof(ConceptBase)))
        {
            return isOwn ? namedTypeSymbol.HasName(type) : namedTypeSymbol.Is(type);
        }
        return Path().SelectMany(outer => outer.Resolving(namedTypeSymbol)).Any(placement => isOwn ? placement.Concept!.GetType() == type : placement.Concepts.Contains(type));
    }

    internal bool Accepts(INamedTypeSymbol namedTypeSymbol)
    {
        return !Is<Closed>()
            || Resolving(namedTypeSymbol).Any()
            || Contents().Any(has => has.Selects(this, namedTypeSymbol));
    }

    internal bool Is<TTrait>() where TTrait : Trait<PlaceContext>
    {
        return ruleBook.Of<PlaceRule>()
            .Where(placeRule => placeRule.Covers(this))
            .SelectMany(placeRule => placeRule.Evaluator?.Required() ?? [])
            .OfType<AreEvaluator<PlaceContext>>()
            .Any(are => are.Trait.Includes<TTrait>());
    }

    internal IEnumerable<Placement> Resolving(INamedTypeSymbol namedTypeSymbol)
    {
        return children.Where(child => child.Concept is IConceptResolver conceptResolver && conceptResolver.Resolve(namedTypeSymbol));
    }

    private IEnumerable<Placement> Path()
    {
        for(Placement? placement = this; placement is not null; placement = placement.parent)
        {
            yield return placement;
        }
    }

    private IEnumerable<Placement> Descendants()
    {
        return children.SelectMany(child => child.Descendants().Prepend(child));
    }

    private IEnumerable<HasEvaluator> Contents()
    {
        return ruleBook.Of<PlaceRule>()
            .Where(placeRule => placeRule.Selects(this))
            .SelectMany(placeRule => placeRule.Evaluator?.Required() ?? [])
            .OfType<HasEvaluator>();
    }

    private static IEnumerable<Type> Bases(Type concept)
    {
        for(Type type = concept; type != typeof(Concept) && type != typeof(ConceptBase); type = type.BaseType!)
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
            ruleBook.Add(new PlaceRule(this, new AreEvaluator<PlaceContext>(Trait)));
        }
        if(Options!.NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(this, new NameEndsWithEvaluator(suffix)));
        }
    }
}
