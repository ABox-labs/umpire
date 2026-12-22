using Microsoft.CodeAnalysis;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements.Strategies;

public sealed class PathStrategy: IPlacementStrategy
{
    char IPlacementStrategy.Separator => Path.DirectorySeparatorChar;

    string IPlacementStrategy.Root(string folder)
    {
        return folder;
    }

    string IPlacementStrategy.Address(INamedTypeSymbol namedTypeSymbol, SyntaxTree syntaxTree)
    {
        return Path.GetDirectoryName(syntaxTree.FilePath)!;
    }

    string IPlacementStrategy.Segment(ConceptOptions conceptOptions)
    {
        return conceptOptions.Folder;
    }
}
