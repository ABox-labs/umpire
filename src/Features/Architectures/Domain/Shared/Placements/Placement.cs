using System.Reflection;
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

    private Placement(Placement parent, Concept concept, bool group, Trait<PlaceContext>? trait) : this(parent.ruleBook, parent.architectureOptions)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Trait = trait;
        Options = concept.Options(architectureOptions);
        Concepts = Bases(concept.GetType()).ToArray();
        Reach = new Reach(this, parent);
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
        return new PlaceSubject(ruleBook.Add(new FolderRule(typeof(TConcept), own)));
    }

    internal IEnumerable<Placement> Resolving(INamedTypeSymbol type)
    {
        return children.Where(child => child.Concept is IConceptResolver resolver && resolver.Resolve(type));
    }

    internal void AddTypeConcepts(IEnumerable<Assembly> assemblies)
    {
        Type[] placed = Descendants().Select(placement => placement.Concept!.GetType()).ToArray();
        foreach(Type type in assemblies.Distinct().SelectMany(Types).Where(type => !type.IsAbstract && IsTypeConcept(type)).Except(placed))
        {
            Child((Concept)Activator.CreateInstance(type)!, false, null);
        }
    }

    private static Type[] Types(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch(ReflectionTypeLoadException exception)
        {
            return exception.Types.OfType<Type>().ToArray();
        }
    }

    private static bool IsTypeConcept(Type type)
    {
        return type.IsSubclassOf(typeof(Concept)) && Bases(type).Any(concept => concept.IsGenericType && concept.GetGenericTypeDefinition() == typeof(Concept<>));
    }

    private IEnumerable<Placement> Descendants()
    {
        return children.SelectMany(child => child.Descendants().Prepend(child));
    }

    internal bool Resolves(Type concept, INamedTypeSymbol namedTypeSymbol)
    {
        return Resolving(namedTypeSymbol).Any(child => child.Concept!.GetType() == concept);
    }

    internal bool Accepts(INamedTypeSymbol namedTypeSymbol)
    {
        return Trait?.Includes<Closed>() != true
            || Resolving(namedTypeSymbol).Any()
            || Contents().Any(has => has.Selects(this, namedTypeSymbol));
    }

    private IEnumerable<Placement> Resolving(INamedTypeSymbol namedTypeSymbol)
    {
        return children.Where(child => child.Concept is IConceptResolver conceptResolver && conceptResolver.Resolve(namedTypeSymbol));
    }

    private IEnumerable<Has> Contents()
    {
        return ruleBook.Of<FolderRule>()
            .Where(folderRule => folderRule.Selects(this))
            .SelectMany(folderRule => folderRule.Evaluator?.Required() ?? [])
            .OfType<Has>();
    }

    private static IEnumerable<Type> Bases(Type concept)
    {
        for(Type type = concept; type != typeof(Concept); type = type.BaseType!)
        {
            yield return type;
        }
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
        if(Options!.NameEndsWith is string suffix)
        {
            ruleBook.Add(new PlaceRule(context => context.Placement == this, new NameEndsWith(suffix)));
        }
    }
}
