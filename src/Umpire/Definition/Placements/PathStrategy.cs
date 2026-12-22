using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Compilations.Domain;

namespace Umpire.Definition.Placements;

internal sealed class PathStrategy
{
    public ConceptMap Map(Placement placement, IReadOnlyList<CSharpCompilation> compilations, string folder)
    {
        INamedTypeSymbol[] namedTypeSymbols = compilations
            .SelectMany(compilation => compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type))
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.Locations[0].IsInSource)
            .ToArray();
        Dictionary<TypeKey, Place> places = new();
        Dictionary<Placement, List<PlaceContext>> placeContexts = new();
        Walk(new Place(placement, folder, null), namedTypeSymbols, places, placeContexts);
        return new ConceptMap(namedTypeSymbols, places, placeContexts);
    }

    private void Walk(Place parent, INamedTypeSymbol[] namedTypeSymbols, Dictionary<TypeKey, Place> places, Dictionary<Placement, List<PlaceContext>> placeContexts)
    {
        foreach(Placement child in parent.Placement.Children)
        {
            string folder = Path.Combine(parent.Folder, child.Concept!.Options().Folder);
            INamedTypeSymbol[] inFolder = In(folder, namedTypeSymbols);
            string[] instanceFolders = child.Group ? Subfolders(folder, inFolder) : [folder];
            foreach(INamedTypeSymbol namedTypeSymbol in inFolder)
            {
                places[new TypeKey(namedTypeSymbol)] = new Place(child, folder, parent);
            }
            foreach(string instanceFolder in instanceFolders)
            {
                Place place = new(child, instanceFolder, parent);
                foreach(INamedTypeSymbol namedTypeSymbol in In(instanceFolder, inFolder))
                {
                    places[new TypeKey(namedTypeSymbol)] = place;
                }
                Walk(place, inFolder, places, placeContexts);
            }
            INamedTypeSymbol[] own = inFolder.Where(namedTypeSymbol => places[new TypeKey(namedTypeSymbol)].Placement == child).ToArray();
            INamedTypeSymbol[] strangers = own.Where(namedTypeSymbol => !instanceFolders.Contains(Path.GetDirectoryName(File(namedTypeSymbol)))).ToArray();
            PlaceContext placeContext = new(folder, child.Group ? instanceFolders.Length : own.Length, strangers);
            if(!placeContexts.TryAdd(child, [placeContext]))
            {
                placeContexts[child].Add(placeContext);
            }
        }
    }

    private string[] Subfolders(string folder, INamedTypeSymbol[] inFolder)
    {
        return inFolder
            .Select(namedTypeSymbol => Path.GetRelativePath(folder, File(namedTypeSymbol)))
            .Where(path => path.Contains(Path.DirectorySeparatorChar))
            .Select(path => Path.Combine(folder, path[..path.IndexOf(Path.DirectorySeparatorChar)]))
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private INamedTypeSymbol[] In(string folder, INamedTypeSymbol[] namedTypeSymbols)
    {
        return namedTypeSymbols.Where(namedTypeSymbol => File(namedTypeSymbol).StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.Ordinal)).ToArray();
    }

    private string File(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Locations[0].SourceTree!.FilePath;
    }
}
