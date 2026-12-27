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
        Place root = new(placement, string.Empty, null);
        Walk(root, addresses.Keys.ToArray());
        placeContexts.Add(Root(placement));
        return new ConceptMap(root, places, placeContexts, compilations, addresses.Count - places.Count);
    }

    private PlaceContext Root(Placement placement)
    {
        return new PlaceContext(placement, string.Empty, placementStrategy.Locate(string.Empty, folder), [], [], UnplacedTypes());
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
        string? file = namedTypeSymbol.Locations
            .Select(location => location.SourceTree)
            .OfType<SyntaxTree>()
            .Select(tree => solution.GetDocument(tree) is SourceGeneratedDocument ? tree.SourceFile() : tree.FilePath)
            .FirstOrDefault(path => path is not null);
        if(file is not null)
        {
            addresses[namedTypeSymbol] = placementStrategy.Address(namedTypeSymbol, file, folder);
        }
    }

    private void Walk(Place parent, INamedTypeSymbol[] namedTypeSymbols)
    {
        ILookup<bool, Placement> children = parent.Placement.Children.ToLookup(child => child.Concept is IConceptResolver);
        Place[] siblings = children[false].Select(child => new Place(child, Combine(parent.Address, placementStrategy.Segment(child.Concept!.Options())), parent)).ToArray();
        foreach(Place place in siblings)
        {
            Visit(place, Own(place, siblings, namedTypeSymbols));
        }
        foreach(Placement child in children[true])
        {
            placeContexts.Add(Resolved(parent, child, namedTypeSymbols));
        }
    }

    private void Visit(Place place, INamedTypeSymbol[] namedTypeSymbols)
    {
        Put(place, namedTypeSymbols);
        if(!place.Placement.Group)
        {
            VisitFolder(place, namedTypeSymbols);
            return;
        }
        string[] folders = Folders(place.Address, namedTypeSymbols);
        placeContexts.Add(new PlaceContext(place.Placement, place.Address, placementStrategy.Locate(place.Address, folder), folders, [], namedTypeSymbols.Where(namedTypeSymbol => addresses[namedTypeSymbol] == place.Address).ToArray()));
        foreach(string address in folders)
        {
            Place folderPlace = place with { Address = address };
            INamedTypeSymbol[] inFolder = In(address, namedTypeSymbols);
            Put(folderPlace, inFolder);
            VisitFolder(folderPlace, inFolder);
        }
    }

    private void VisitFolder(Place place, INamedTypeSymbol[] namedTypeSymbols)
    {
        Walk(place, namedTypeSymbols);
        ILookup<bool, INamedTypeSymbol> own = namedTypeSymbols
            .Where(namedTypeSymbol => places[namedTypeSymbol] == place)
            .ToLookup(namedTypeSymbol => addresses[namedTypeSymbol] == place.Address && place.Placement.Accepts(namedTypeSymbol));
        placeContexts.Add(Context(place, own[true], own[false]));
    }

    private PlaceContext Resolved(Place parent, Placement placement, INamedTypeSymbol[] namedTypeSymbols)
    {
        return Context(parent with { Placement = placement }, namedTypeSymbols.Where(namedTypeSymbol => places.ContainsKey(namedTypeSymbol) && parent.Placement.Resolves(placement.Concept!.GetType(), namedTypeSymbol)), []);
    }

    private PlaceContext Context(Place place, IEnumerable<INamedTypeSymbol> types, IEnumerable<INamedTypeSymbol> unplacedTypes)
    {
        return new PlaceContext(place.Placement, place.Address, placementStrategy.Locate(place.Address, folder), [place.Address], types.ToArray(), unplacedTypes.ToArray());
    }

    private void Put(Place place, INamedTypeSymbol[] namedTypeSymbols)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in namedTypeSymbols)
        {
            places[namedTypeSymbol] = place;
        }
    }

    private string[] Folders(string address, INamedTypeSymbol[] namedTypeSymbols)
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

    private INamedTypeSymbol[] Own(Place place, Place[] siblings, INamedTypeSymbol[] namedTypeSymbols)
    {
        IEnumerable<INamedTypeSymbol> others = siblings
            .Where(sibling => sibling.Address != place.Address && IsIn(place.Address, sibling.Address))
            .SelectMany(sibling => In(sibling.Address, namedTypeSymbols));
        return In(place.Address, namedTypeSymbols).Except<INamedTypeSymbol>(others, SymbolEqualityComparer.Default).ToArray();
    }

    private INamedTypeSymbol[] In(string address, INamedTypeSymbol[] namedTypeSymbols)
    {
        return namedTypeSymbols.Where(namedTypeSymbol => IsIn(address, addresses[namedTypeSymbol])).ToArray();
    }

    private bool IsIn(string address, string other)
    {
        return other == address || other.StartsWith(address + placementStrategy.Separator, StringComparison.Ordinal);
    }

    private string Combine(string address, string segment)
    {
        return address.Length == 0 ? segment : address + placementStrategy.Separator + segment;
    }
}
