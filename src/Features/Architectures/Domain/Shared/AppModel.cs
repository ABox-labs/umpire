using System.Collections.Concurrent;
using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Walk;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public sealed class AppModel
{
    private readonly ConcurrentDictionary<Type, object> added = new();

    internal AppModel(Solution solution, IReadOnlyList<Compilation> compilations)
    {
        Solution = solution;
        SourceTypes = new SourceTypes(solution, compilations);
        Types = SourceTypes.All().ToArray();
        TypeConnections = new TypeConnections(Types, SourceTypes);
        TypeUses = new TypeUses(SourceTypes);
    }

    public Solution Solution
    {
        get;
    }

    public IReadOnlyList<INamedTypeSymbol> Types
    {
        get;
    }

    public TypeConnections TypeConnections
    {
        get;
    }

    public TypeUses TypeUses
    {
        get;
    }

    internal SourceTypes SourceTypes
    {
        get;
    }

    public T Get<T>(Func<AppModel, T> create) where T : class
    {
        return (T)added.GetOrAdd(typeof(T), _ => create(this));
    }

    public INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        return SourceTypes.Source(namedTypeSymbol);
    }

    public Compilation? Compilation(INamedTypeSymbol namedTypeSymbol)
    {
        return SourceTypes.Compilation(namedTypeSymbol);
    }
}
