using Microsoft.CodeAnalysis;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements;

public interface IPlacementStrategy
{
    char Separator
    {
        get;
    }

    string Address(INamedTypeSymbol namedTypeSymbol, SyntaxTree syntaxTree, string folder);

    string Segment(ConceptOptions conceptOptions);

    Location Locate(string address, string folder);
}
