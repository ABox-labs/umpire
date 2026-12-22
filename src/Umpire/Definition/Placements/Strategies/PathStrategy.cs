using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements.Strategies;

public sealed class PathStrategy: IPlacementStrategy
{
    public char Separator => Path.DirectorySeparatorChar;

    public string Address(INamedTypeSymbol namedTypeSymbol, SyntaxTree syntaxTree, string folder)
    {
        string address = Path.GetRelativePath(folder, Path.GetDirectoryName(syntaxTree.FilePath)!);
        return address == "." ? string.Empty : address;
    }

    public string Segment(ConceptOptions conceptOptions)
    {
        return conceptOptions.Folder;
    }

    public Location Locate(string address, string folder)
    {
        return Location.Create(Path.Combine(folder, address), new TextSpan(), new LinePositionSpan());
    }
}
