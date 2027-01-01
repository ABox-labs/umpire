using System.ComponentModel;
using System.Runtime.CompilerServices;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed partial class Placement
{
    private const string NoFolder = "A concept with IConceptResolver has no folder, so it takes no placement trait.";
    private readonly List<Placement> children = new();
    private readonly List<Placement> resolvers;
    private readonly Placement? parent;
    private readonly ArchitectureOptions architectureOptions;

    internal Placement(ArchitectureOptions architectureOptions) : this(architectureOptions, new())
    {
    }

    private Placement(ArchitectureOptions architectureOptions, List<Placement> resolvers)
    {
        this.resolvers = resolvers;
        this.architectureOptions = architectureOptions;
        Trait = architectureOptions.PlacementTrait;
        Reach = new Reach(this, null);
    }

    private Placement(Placement parent, ConceptBase concept, bool group, PlacementTrait? trait, ResultTrait? result) : this(parent.architectureOptions, parent.resolvers)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Options = concept.Options(architectureOptions);
        Trait = trait ?? Options.PlacementTrait ?? architectureOptions.PlacementTrait;
        Result = result ?? Options.ResultTrait;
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

    public PlacementTrait Trait
    {
        get;
    }

    public ResultTrait? Result
    {
        get;
    }

    public IReadOnlyList<Placement> Children => children;

    internal Statement? Statement
    {
        get; private set;
    }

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

    internal bool IsReplaced => resolvers.Contains(this) && parent!.Descendants().Any(placement => placement.Type == Type);

    internal Reach Reach
    {
        get;
    }

    public Placement Add(Type type, ResultTrait? result = null)
    {
        return Child(Create(type), false, null, result);
    }

    public Placement Add<TConcept>(PlacementTrait trait, ResultTrait? result = null) where TConcept : Concept, new()
    {
        return Child(new TConcept(), false, trait, result);
    }

    [Obsolete(NoFolder, true)]
    [OverloadResolutionPriority(1)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Placement Add<TConcept>(PlacementTrait trait, ResultTrait? result = null, IConceptResolver? conceptResolver = null) where TConcept : IConceptResolver
    {
        throw new ArgumentException(NoFolder);
    }

    public Placement AddGroup<TConcept>(ResultTrait? result = null) where TConcept : Concept, new()
    {
        return Child(new TConcept().RequireFolder(), true, null, result);
    }

    public Placement AddGroup<TConcept>(PlacementTrait trait, ResultTrait? result = null) where TConcept : Concept, new()
    {
        return Child(new TConcept().RequireFolder(), true, trait, result);
    }

    public Placement And(Type type, ResultTrait? result = null)
    {
        return parent!.Add(type, result);
    }

    public Placement And<TConcept>(PlacementTrait trait, ResultTrait? result = null) where TConcept : Concept, new()
    {
        return parent!.Add<TConcept>(trait, result);
    }

    [Obsolete(NoFolder, true)]
    [OverloadResolutionPriority(1)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Placement And<TConcept>(PlacementTrait trait, ResultTrait? result = null, IConceptResolver? conceptResolver = null) where TConcept : IConceptResolver
    {
        throw new ArgumentException(NoFolder);
    }

    internal void AddResolvers(IEnumerable<ConceptBase> concepts)
    {
        IEnumerable<ConceptBase> added = Descendants().Select(placement => placement.Concept!).Where(concept => concept is IConceptResolver and not NamedType);
        resolvers.AddRange(concepts.Concat(added)
            .DistinctBy(concept => concept is NamedType namedType ? namedType.Type : concept.GetType())
            .Select(concept => new Placement(this, concept, false, null, null)));
    }

    internal IEnumerable<Placement> Defined()
    {
        return Descendants().Where(placement => placement.Concept is not IConceptResolver).Concat(resolvers);
    }

    internal IEnumerable<Placement> Outer()
    {
        for(Placement? outer = parent; outer?.Concept is not null; outer = outer.parent)
        {
            yield return outer;
        }
    }

    internal IEnumerable<Placement> WithResult()
    {
        return Descendants().Where(placement => placement.Result is not null);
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

    internal bool Names(INamedTypeSymbol namedTypeSymbol)
    {
        return Resolving(children, namedTypeSymbol).Any();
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

    private Statement State(PlacementTrait? trait, ResultTrait? result)
    {
        if(result is null && Result is IRulePart part)
        {
            return new Statement($"ResultTrait = {part.Code}", Concept!.GetType());
        }
        object?[] arguments = [Type, trait, result];
        return new Statement(CSharp.Call(Group ? "AddGroup" : "Add", arguments.OfType<object>().Select(argument => KeyValuePair.Create(string.Empty, argument)).ToArray()), Statement.Writer());
    }

    private Placement Child(ConceptBase concept, bool group, PlacementTrait? trait, ResultTrait? result)
    {
        Concept?.RequireFolder();
        Placement child = new(this, concept, group, trait, result);
        child.Statement = child.State(trait, result);
        children.Add(child);
        return child;
    }
}
