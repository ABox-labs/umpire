using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Architectures.Placements;

public sealed record PlaceContext: IRuleContext
{
    internal PlaceContext(Place place, Location location, IReadOnlyList<string> places, IReadOnlyList<INamedTypeSymbol> types, IReadOnlyList<INamedTypeSymbol> unplacedTypes, IServiceProvider models)
    {
        Placement = place.Placement;
        Name = place.Name;
        Location = location;
        Places = places;
        Types = types;
        UnplacedTypes = unplacedTypes;
        Models = models;
    }

    public Type? Concept => Placement.Concept?.GetType();

    public string ConceptName => Concept?.Name ?? string.Empty;

    public string Name
    {
        get;
    }

    public Location Location
    {
        get;
    }

    public IReadOnlyList<string> Places
    {
        get;
    }

    public IReadOnlyList<INamedTypeSymbol> Types
    {
        get; internal init;
    }

    public IReadOnlyList<INamedTypeSymbol> UnplacedTypes
    {
        get;
    }

    internal IServiceProvider Models
    {
        get;
    }

    internal Placement Placement
    {
        get;
    }

    internal bool IsGroup => Placement.Group && !Places.Contains(Name);

    public TModel Get<TModel>() where TModel : class
    {
        return Models.GetRequiredService<Model<TModel>>().Value;
    }

    internal bool Contains(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.ContainingType is INamedTypeSymbol outer ? Contains(outer) : Types.Contains<INamedTypeSymbol>(namedTypeSymbol, SymbolEqualityComparer.Default);
    }

    string IRuleContext.Description => UnplacedTypes.Count == 0 ? $"place '{Name}'" : $"place '{Name}' with unplaced types {string.Join(", ", UnplacedTypes.Select(namedTypeSymbol => namedTypeSymbol.Name).Order(StringComparer.Ordinal))}";

    string IRuleContext.FixTarget => $"the contents of '{Name}'";

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Placement.Reach.Replaces(near, far);
    }
}
