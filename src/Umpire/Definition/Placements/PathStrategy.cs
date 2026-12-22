using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.Definition.Placements;

internal sealed class PathStrategy
{
    public ConceptMap Map(Placement placement, ProjectCompilation projectCompilation)
    {
        INamedTypeSymbol[] namedTypeSymbols = projectCompilation.Compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type)
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => namedTypeSymbol.Locations[0].IsInSource)
            .ToArray();
        Dictionary<INamedTypeSymbol, Placement> owners = new(SymbolEqualityComparer.Default);
        Dictionary<Placement, List<PlaceContext>> placeContexts = new();
        Walk(placement, projectCompilation.Folder, namedTypeSymbols, owners, placeContexts);
        return new ConceptMap(owners, placeContexts);
    }

    private void Walk(Placement parent, string parentFolder, INamedTypeSymbol[] namedTypeSymbols, Dictionary<INamedTypeSymbol, Placement> owners, Dictionary<Placement, List<PlaceContext>> placeContexts)
    {
        foreach(Placement child in parent.Children)
        {
            string folder = Path.Combine(parentFolder, child.Concept!.Options().Folder);
            INamedTypeSymbol[] inFolder = namedTypeSymbols.Where(namedTypeSymbol => File(namedTypeSymbol).StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.Ordinal)).ToArray();
            string[] instanceFolders = child.Group ? Subfolders(folder, inFolder) : [folder];
            foreach(INamedTypeSymbol namedTypeSymbol in inFolder)
            {
                owners[namedTypeSymbol] = child;
            }
            foreach(string instanceFolder in instanceFolders)
            {
                Walk(child, instanceFolder, inFolder, owners, placeContexts);
            }
            INamedTypeSymbol[] own = inFolder.Where(namedTypeSymbol => owners[namedTypeSymbol] == child).ToArray();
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

    private string File(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Locations[0].SourceTree!.FilePath;
    }
}
