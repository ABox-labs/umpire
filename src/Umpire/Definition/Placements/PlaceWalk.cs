using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.Definition.Placements;

internal sealed class PlaceWalk(IPlacementStrategy placementStrategy)
{
    public ConceptMap Map(Placement placement, IReadOnlyList<ProjectCompilation> projectCompilations, string folder)
    {
        HashSet<SyntaxTree> generatedSyntaxTrees = projectCompilations.SelectMany(projectCompilation => projectCompilation.GeneratedSyntaxTrees).ToHashSet();
        Dictionary<INamedTypeSymbol, string> addresses = new(SymbolEqualityComparer.Default);
        foreach(INamedTypeSymbol namedTypeSymbol in projectCompilations.SelectMany(projectCompilation => projectCompilation.Compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type)).OfType<INamedTypeSymbol>().Where(namedTypeSymbol => namedTypeSymbol.ContainingType is null))
        {
            SyntaxTree? syntaxTree = namedTypeSymbol.Locations.Select(location => location.SourceTree).FirstOrDefault(tree => tree is not null && !generatedSyntaxTrees.Contains(tree));
            if(syntaxTree is not null)
            {
                addresses[namedTypeSymbol] = placementStrategy.Address(namedTypeSymbol, syntaxTree, folder);
            }
        }
        INamedTypeSymbol[] namedTypeSymbols = addresses.Keys.ToArray();
        Dictionary<TypeKey, Place> places = new();
        Dictionary<Placement, List<PlaceContext>> placeContexts = new();
        Walk(new Place(placement, string.Empty, null), namedTypeSymbols, addresses, places, placeContexts, folder);
        return new ConceptMap(namedTypeSymbols, places, placeContexts);
    }

    private void Walk(Place parent, INamedTypeSymbol[] namedTypeSymbols, Dictionary<INamedTypeSymbol, string> addresses, Dictionary<TypeKey, Place> places, Dictionary<Placement, List<PlaceContext>> placeContexts, string folder)
    {
        foreach(Placement child in parent.Placement.Children)
        {
            string address = Combine(parent.Address, placementStrategy.Segment(child.Concept!.Options()));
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
                Walk(place, inAddress, addresses, places, placeContexts, folder);
            }
            INamedTypeSymbol[] own = inAddress.Where(namedTypeSymbol => places[new TypeKey(namedTypeSymbol)].Placement == child).ToArray();
            INamedTypeSymbol[] strangers = own.Where(namedTypeSymbol => !instanceAddresses.Contains(addresses[namedTypeSymbol])).ToArray();
            INamedTypeSymbol[] types = own.Where(namedTypeSymbol => instanceAddresses.Contains(addresses[namedTypeSymbol])).ToArray();
            PlaceContext placeContext = new(child, address, placementStrategy.Locate(address, folder), child.Group ? instanceAddresses.Length : types.Length, types, strangers);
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
