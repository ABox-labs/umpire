using ABox.Umpire.Definition.Concepts;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Placements;

public interface IPlacementStrategy
{
    char Separator
    {
        get;
    }

    string Address(INamedTypeSymbol namedTypeSymbol, SyntaxTree syntaxTree, string folder);

    bool IsInRoot(string address);

    string Segment(ConceptOptions conceptOptions);

    Location Locate(string address, string folder);
}
