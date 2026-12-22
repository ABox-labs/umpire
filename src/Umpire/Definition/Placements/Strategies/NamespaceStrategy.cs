using Microsoft.CodeAnalysis;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements.Strategies;

public sealed class NamespaceStrategy: IPlacementStrategy
{
    public char Separator => '.';

    public string Address(INamedTypeSymbol namedTypeSymbol, SyntaxTree syntaxTree, string folder)
    {
        string name = namedTypeSymbol.ContainingNamespace.ToDisplayString();
        string root = namedTypeSymbol.ContainingAssembly.Name;
        return name == root ? string.Empty : name.StartsWith(root + ".", StringComparison.Ordinal) ? name[(root.Length + 1)..] : name;
    }

    public string Segment(ConceptOptions conceptOptions)
    {
        return conceptOptions.Namespace ?? conceptOptions.Folder;
    }

    public Location Locate(string address, string folder)
    {
        return Location.None;
    }
}
