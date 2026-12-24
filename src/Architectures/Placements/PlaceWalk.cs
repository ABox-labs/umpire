using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed class PlaceWalk(IPlacementStrategy placementStrategy, string folder)
{
    private readonly Dictionary<INamedTypeSymbol, string> addresses = new(SymbolEqualityComparer.Default);
    private readonly Dictionary<INamedTypeSymbol, Place> places = new(SymbolEqualityComparer.Default);
    private readonly List<PlaceContext> placeContexts = new();

    public ConceptMap Map(Placement placement, Solution solution, IReadOnlyList<Compilation> compilations)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in compilations.SelectMany(OuterTypes))
        {
            ReadAddress(namedTypeSymbol, solution);
        }
        Walk(new Place(placement, string.Empty, null), addresses.Keys.ToArray());
        placeContexts.Add(Root(placement));
        return new ConceptMap(places, placeContexts, compilations, addresses.Count - places.Count);
    }

    private PlaceContext Root(Placement placement)
    {
        return new PlaceContext(placement, string.Empty, placementStrategy.Locate(string.Empty, folder), 0, [], UnplacedTypes());
    }

    private INamedTypeSymbol[] UnplacedTypes()
    {
        return addresses.Keys
            .Where(namedTypeSymbol => !places.ContainsKey(namedTypeSymbol) && placementStrategy.IsInRoot(addresses[namedTypeSymbol]))
            .ToArray();
    }

    private IEnumerable<INamedTypeSymbol> OuterTypes(Compilation compilation)
    {
        return compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type)
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.ContainingType is null);
    }

    private void ReadAddress(INamedTypeSymbol namedTypeSymbol, Solution solution)
    {
        SyntaxTree? syntaxTree = namedTypeSymbol.Locations
            .Select(location => location.SourceTree)
            .FirstOrDefault(tree => solution.GetDocument(tree) is not null);
        if(syntaxTree is not null)
        {
            addresses[namedTypeSymbol] = placementStrategy.Address(namedTypeSymbol, syntaxTree, folder);
        }
    }

    private void Walk(Place parent, INamedTypeSymbol[] namedTypeSymbols)
    {
        foreach(Placement child in parent.Placement.Children)
        {
            string address = Combine(parent.Address, placementStrategy.Segment(child.Concept!.Options()));
            Visit(new Place(child, address, parent), In(address, namedTypeSymbols));
        }
    }

    private void Visit(Place place, INamedTypeSymbol[] namedTypeSymbols)
    {
        string[] instances = place.Placement.Group ? Instances(place.Address, namedTypeSymbols) : [place.Address];
        Put(place, namedTypeSymbols);
        foreach(string instance in instances)
        {
            Place instancePlace = new(place.Placement, instance, place.Parent);
            INamedTypeSymbol[] inInstance = In(instance, namedTypeSymbols);
            Put(instancePlace, inInstance);
            Walk(instancePlace, inInstance);
        }
        placeContexts.Add(Context(place, instances, namedTypeSymbols));
    }

    private void Put(Place place, INamedTypeSymbol[] namedTypeSymbols)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in namedTypeSymbols)
        {
            places[namedTypeSymbol] = place;
        }
    }

    private PlaceContext Context(Place place, string[] instances, INamedTypeSymbol[] namedTypeSymbols)
    {
        ILookup<bool, INamedTypeSymbol> own = namedTypeSymbols
            .Where(namedTypeSymbol => places[namedTypeSymbol].Placement == place.Placement)
            .ToLookup(namedTypeSymbol => instances.Contains(addresses[namedTypeSymbol]));
        INamedTypeSymbol[] types = own[true].ToArray();
        int count = place.Placement.Group ? instances.Length : types.Length;
        return new PlaceContext(place.Placement, place.Address, placementStrategy.Locate(place.Address, folder), count, types, own[false].ToArray());
    }

    private string[] Instances(string address, INamedTypeSymbol[] namedTypeSymbols)
    {
        return namedTypeSymbols
            .Select(namedTypeSymbol => addresses[namedTypeSymbol])
            .Where(typeAddress => typeAddress != address)
            .Select(typeAddress => typeAddress[(address.Length + 1)..])
            .Select(rest => Combine(address, rest.Split(placementStrategy.Separator)[0]))
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private INamedTypeSymbol[] In(string address, INamedTypeSymbol[] namedTypeSymbols)
    {
        return namedTypeSymbols
            .Where(namedTypeSymbol => addresses[namedTypeSymbol] == address || addresses[namedTypeSymbol].StartsWith(address + placementStrategy.Separator, StringComparison.Ordinal))
            .ToArray();
    }

    private string Combine(string address, string segment)
    {
        return address.Length == 0 ? segment : address + placementStrategy.Separator + segment;
    }
}
