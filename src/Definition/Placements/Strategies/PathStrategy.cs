using ABox.Umpire.Definition.Concepts;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace ABox.Umpire.Definition.Placements.Strategies;

public sealed class PathStrategy: IPlacementStrategy
{
    public char Separator => '/';

    public string Address(INamedTypeSymbol namedTypeSymbol, SyntaxTree syntaxTree, string folder)
    {
        string address = Path.GetRelativePath(folder, Path.GetDirectoryName(syntaxTree.FilePath)!);
        return address == "." ? string.Empty : Normalize(address);
    }

    public bool IsInRoot(string address)
    {
        return !Path.IsPathRooted(address) && address.Split(Separator)[0] != "..";
    }

    public string Segment(ConceptOptions conceptOptions)
    {
        return Normalize(conceptOptions.Folder);
    }

    public Location Locate(string address, string folder)
    {
        return Location.Create(Path.GetFullPath(address, folder), new TextSpan(), new LinePositionSpan());
    }

    private string Normalize(string path)
    {
        return path.Replace(Path.DirectorySeparatorChar, Separator);
    }
}
