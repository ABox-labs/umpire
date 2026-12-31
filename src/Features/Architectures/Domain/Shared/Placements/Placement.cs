using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed partial class Placement
{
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
        Reach = new Reach(this, null);
    }

    private Placement(Placement parent, ConceptBase concept, bool group, Contents? contents, Count? count) : this(parent.architectureOptions, parent.resolvers)
    {
        this.parent = parent;
        Concept = concept;
        Group = group;
        Count = count;
        Options = concept.Options(architectureOptions);
        Contents = contents ?? Options.Contents;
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

    public Contents? Contents
    {
        get;
    }

    public Count? Count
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

    internal bool IsReplaced => resolvers.Contains(this) && parent!.Descendants().Any(placement => placement.Type == Type);

    internal Reach Reach
    {
        get;
    }

    public Placement Add(Type type, Count? count = null)
    {
        return Child(Create(type), false, null, count);
    }

    public Placement Add(Type type, Contents contents, Count? count = null)
    {
        return Child(Create(type), false, contents, count);
    }

    public Placement AddGroup<TConcept>(Count? count = null) where TConcept : Concept, new()
    {
        return Child(new TConcept().RequireFolder(), true, null, count);
    }

    public Placement AddGroup<TConcept>(Contents contents, Count? count = null) where TConcept : Concept, new()
    {
        return Child(new TConcept().RequireFolder(), true, contents, count);
    }

    public Placement And(Type type, Count? count = null)
    {
        return parent!.Add(type, count);
    }

    public Placement And(Type type, Contents contents, Count? count = null)
    {
        return parent!.Add(type, contents, count);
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

    internal IEnumerable<Placement> Counted()
    {
        return Descendants().Where(placement => placement.Count is not null);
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

    private Placement Child(ConceptBase concept, bool group, Contents? contents, Count? count)
    {
        Concept?.RequireFolder();
        Placement child = new(this, concept, group, contents, count);
        children.Add(child);
        return child;
    }
}
