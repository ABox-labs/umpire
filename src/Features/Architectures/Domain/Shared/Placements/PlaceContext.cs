using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed record PlaceContext: IRuleContext
{
    internal PlaceContext(Place place, Location location, IReadOnlyList<string> places, IReadOnlyList<INamedTypeSymbol> types, IReadOnlyList<INamedTypeSymbol> unplacedTypes)
    {
        Placement = place.Placement;
        Name = place.Name;
        Location = location;
        Places = places;
        Types = types;
        UnplacedTypes = unplacedTypes;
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

    internal Placement Placement
    {
        get;
    }

    internal bool IsGroup => Placement.Group && !Places.Contains(Name);

    string IRuleContext.Description => UnplacedTypes.Count == 0 ? $"place '{Name}'" : $"place '{Name}' with unplaced types {string.Join(", ", UnplacedTypes.Select(namedTypeSymbol => namedTypeSymbol.Name).Order(StringComparer.Ordinal))}";

    string IRuleContext.FixTarget => $"the contents of '{Name}'";

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Placement.Reach.Replaces(near, far);
    }
}
