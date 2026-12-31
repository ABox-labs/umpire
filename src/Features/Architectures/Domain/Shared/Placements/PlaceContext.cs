using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Architectures.Placements;

public sealed record PlaceContext: IRuleContext
{
    internal PlaceContext(Place place, Location location, IReadOnlyList<string> places, IReadOnlyList<INamedTypeSymbol> types, IReadOnlyList<INamedTypeSymbol> unplacedTypes, IServiceProvider models)
    {
        Place = place;
        Location = location;
        Places = places;
        Types = types;
        UnplacedTypes = unplacedTypes;
        Models = models;
    }

    public Type? Concept => Placement.Type;

    public string ConceptName => Concept?.Title() ?? string.Empty;

    public string Name => Place.Name.Length == 0 ? "." : Place.Name;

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

    internal Place Place
    {
        get;
    }

    internal Placement Placement => Place.Placement;

    internal bool IsGroup => Placement.Group && !Places.Contains(Place.Name);

    public TModel Get<TModel>() where TModel : class
    {
        return Models.GetRequiredService<Model<TModel>>().Value;
    }

    internal bool Contains(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.ContainingType is INamedTypeSymbol outer ? Contains(outer) : Types.Contains<INamedTypeSymbol>(namedTypeSymbol, SymbolEqualityComparer.Default);
    }

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Placement.Reach.Replaces(near, far);
    }
}
