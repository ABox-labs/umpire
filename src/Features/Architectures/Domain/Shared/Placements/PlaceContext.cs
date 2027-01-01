using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed record PlaceContext: IRuleContext
{
    internal PlaceContext(PlaceContent content, AppModel appModel)
    {
        Place = content.Place;
        Location = content.Location;
        Places = content.Places;
        Types = content.Types;
        UnplacedTypes = content.UnplacedTypes;
        AppModel = appModel;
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

    internal AppModel AppModel
    {
        get;
    }

    internal Place Place
    {
        get;
    }

    internal Placement Placement => Place.Placement;

    internal bool IsGroup => Placement.Group && !Places.Contains(Place.Name);

    public TModel Get<TModel>() where TModel : class, IRuleModel
    {
        return AppModel.Get<TModel>();
    }

    internal IEnumerable<PlaceContext> Members()
    {
        return Get<ConceptMap>().PlaceContents
            .Where(content => content.Place.Placement == Placement && Places.Contains(content.Place.Name) && content.Place != Place)
            .Select(content => new PlaceContext(content, AppModel));
    }

    internal bool Contains(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.ContainingType is INamedTypeSymbol outer ? Contains(outer) : Types.Contains<INamedTypeSymbol>(namedTypeSymbol, SymbolEqualityComparer.Default);
    }

    string IRuleContext.Title => $"{ConceptName} {(IsGroup ? "group" : "place")} '{Name}'";

    bool IRuleContext.Replaces(Type near, Type far)
    {
        return Placement.Reach.Replaces(near, far);
    }
}
