using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Compilations.Domain;

namespace Umpire.Definition.Placements;

internal sealed class PlaceWalk(IPlacementStrategy placementStrategy)
{
    public ConceptMap Map(Placement placement, IReadOnlyList<CSharpCompilation> compilations, string folder)
    {
        INamedTypeSymbol[] namedTypeSymbols = compilations
            .SelectMany(compilation => compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type))
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.Locations[0].IsInSource)
            .ToArray();
        Dictionary<INamedTypeSymbol, string> addresses = namedTypeSymbols.ToDictionary<INamedTypeSymbol, INamedTypeSymbol, string>(namedTypeSymbol => namedTypeSymbol, placementStrategy.Address, SymbolEqualityComparer.Default);
        Dictionary<TypeKey, Place> places = new();
        Dictionary<Placement, List<PlaceContext>> placeContexts = new();
        Walk(new Place(placement, placementStrategy.Root(folder), null), namedTypeSymbols, addresses, places, placeContexts);
        return new ConceptMap(namedTypeSymbols, places, placeContexts);
    }

    private void Walk(Place parent, INamedTypeSymbol[] namedTypeSymbols, Dictionary<INamedTypeSymbol, string> addresses, Dictionary<TypeKey, Place> places, Dictionary<Placement, List<PlaceContext>> placeContexts)
    {
        foreach(Placement child in parent.Placement.Children)
        {
            string address = Combine(parent.Folder, placementStrategy.Segment(child.Concept!.Options()));
            INamedTypeSymbol[] inAddress = In(address, namedTypeSymbols, addresses);
            string[] instanceAddresses = child.Group ? Instances(address, inAddress, addresses) : [address];
            foreach(INamedTypeSymbol namedTypeSymbol in inAddress)
            {
                places[new TypeKey(namedTypeSymbol)] = new Place(child, address, parent);
            }
            foreach(string instanceAddress in instanceAddresses)
            {
                Place place = new(child, instanceAddress, parent);
                foreach(INamedTypeSymbol namedTypeSymbol in In(instanceAddress, inAddress, addresses))
                {
                    places[new TypeKey(namedTypeSymbol)] = place;
                }
                Walk(place, inAddress, addresses, places, placeContexts);
            }
            INamedTypeSymbol[] own = inAddress.Where(namedTypeSymbol => places[new TypeKey(namedTypeSymbol)].Placement == child).ToArray();
            INamedTypeSymbol[] strangers = own.Where(namedTypeSymbol => !instanceAddresses.Contains(addresses[namedTypeSymbol])).ToArray();
            PlaceContext placeContext = new(address, child.Group ? instanceAddresses.Length : own.Length, strangers);
            if(!placeContexts.TryAdd(child, [placeContext]))
            {
                placeContexts[child].Add(placeContext);
            }
        }
    }

    private string[] Instances(string address, INamedTypeSymbol[] inAddress, Dictionary<INamedTypeSymbol, string> addresses)
    {
        return inAddress
            .Select(namedTypeSymbol => addresses[namedTypeSymbol])
            .Where(typeAddress => typeAddress != address)
            .Select(typeAddress => typeAddress[(address.Length + 1)..])
            .Select(rest => Combine(address, rest.Split(placementStrategy.Separator)[0]))
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private INamedTypeSymbol[] In(string address, INamedTypeSymbol[] namedTypeSymbols, Dictionary<INamedTypeSymbol, string> addresses)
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
