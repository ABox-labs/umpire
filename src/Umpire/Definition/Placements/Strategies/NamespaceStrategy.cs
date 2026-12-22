using Microsoft.CodeAnalysis;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements.Strategies;

public sealed class NamespaceStrategy: IPlacementStrategy
{
    char IPlacementStrategy.Separator => '.';

    string IPlacementStrategy.Root(string folder)
    {
        return string.Empty;
    }

    string IPlacementStrategy.Address(INamedTypeSymbol namedTypeSymbol, SyntaxTree syntaxTree)
    {
        string name = namedTypeSymbol.ContainingNamespace.ToDisplayString();
        string root = namedTypeSymbol.ContainingAssembly.Name;
        return name == root ? string.Empty : name.StartsWith(root + ".", StringComparison.Ordinal) ? name[(root.Length + 1)..] : name;
    }

    string IPlacementStrategy.Segment(ConceptOptions conceptOptions)
    {
        return conceptOptions.Namespace ?? conceptOptions.Folder;
    }
}
