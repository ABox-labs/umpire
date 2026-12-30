using ABox.Umpire.Architectures.Placements.Evaluators;
using ABox.Umpire.Architectures.Placements.Steps;
using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed partial class Placement
{
    private readonly List<Placement> children = new();
    private readonly List<Placement> resolvers;
    private readonly Placement? parent;
    private readonly RuleBook ruleBook;
    private readonly ArchitectureOptions architectureOptions;

    internal Placement(RuleBook ruleBook, ArchitectureOptions architectureOptions) : this(ruleBook, architectureOptions, new())
    {
    }

    private Placement(RuleBook ruleBook, ArchitectureOptions architectureOptions, List<Placement> resolvers)
    {
        this.resolvers = resolvers;
        this.ruleBook = ruleBook;
        this.architectureOptions = architectureOptions;
        Reach = new Reach(this, null);
    }

    private Placement(Placement parent, ConceptBase concept, bool group, Trait<PlaceContext>? trait) : this(parent.ruleBook, parent.architectureOptions, parent.resolvers)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Trait = trait;
        Options = concept.Options(architectureOptions);
        Concepts = concept is NamedType namedType ? [namedType.Type] : Bases(concept.GetType()).ToArray();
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

    internal Type? Type => Concepts.FirstOrDefault();

    internal IReadOnlyList<Placement> Resolvers => resolvers;

    private bool IsPart => Concept is IConceptResolver && !resolvers.Contains(this);

    internal bool IsReplaced => resolvers.Contains(this) && parent!.Descendants().Any(placement => placement.Type == Type);

    internal Reach Reach
    {
        get;
    }

    public Placement Add(Type type, Trait<PlaceContext>? trait = null)
    {
        return Child(Create(type), false, trait);
    }

    public Placement AddGroup<TConcept>(Trait<PlaceContext>? trait = null) where TConcept : Concept, new()
    {
        return Child(new TConcept().RequireFolder(), true, trait);
    }

    public Placement And(Type type, Trait<PlaceContext>? trait = null)
    {
        return parent!.Add(type, trait);
    }

    public PlaceSubject For<TConcept>(Own? own = null) where TConcept : Concept
    {
        return new PlaceSubject(ruleBook.Add(new PlaceRule(typeof(TConcept), own)));
    }

    internal void AddResolvers(IEnumerable<ConceptBase> concepts)
    {
        IEnumerable<ConceptBase> added = Descendants().Select(placement => placement.Concept!).Where(concept => concept is IConceptResolver and not NamedType);
        foreach(ConceptBase concept in concepts.Concat(added).DistinctBy(concept => concept.GetType()).ToArray())
        {
            Placement resolver = new(this, concept, false, null);
            resolvers.Add(resolver);
            resolver.AddRules();
        }
    }

    internal bool Selects(Type type, bool isOwn, INamedTypeSymbol namedTypeSymbol)
    {
        if(!type.IsSubclassOf(typeof(ConceptBase)))
        {
            return isOwn ? namedTypeSymbol.HasName(type) : namedTypeSymbol.Is(type);
        }
        return Resolving(namedTypeSymbol).Any(placement => isOwn ? placement.Type == type : placement.Concepts.Contains(type));
    }

    internal bool Holds(Type concept, INamedTypeSymbol namedTypeSymbol)
    {
        return Concepts.Contains(concept) || Resolving(children, namedTypeSymbol).Any(child => child.Concepts.Contains(concept));
    }

    internal bool Accepts(INamedTypeSymbol namedTypeSymbol)
    {
        return !Is<Closed>()
            || Resolving(children, namedTypeSymbol).Any()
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
        return Resolving(resolvers, namedTypeSymbol);
    }

    private static IEnumerable<Placement> Resolving(IEnumerable<Placement> placements, INamedTypeSymbol namedTypeSymbol)
    {
        return placements.Where(placement => placement.Concept is IConceptResolver conceptResolver && conceptResolver.Resolve(namedTypeSymbol));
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

    private static ConceptBase Create(Type type)
    {
        if(!type.IsSubclassOf(typeof(ConceptBase)))
        {
            return new NamedType(type);
        }
        return type.IsAbstract
            ? throw new ArgumentException($"{type.Name} is abstract. Add needs a concept that is not abstract.")
            : (ConceptBase)Activator.CreateInstance(type)!;
    }

    private Placement Child(ConceptBase concept, bool group, Trait<PlaceContext>? trait)
    {
        Concept?.RequireFolder();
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
        if(Options!.NameEndsWith is string suffix && !IsPart)
        {
            ruleBook.Add(new PlaceRule(this, new NameEndsWithEvaluator(suffix)));
        }
    }
}
