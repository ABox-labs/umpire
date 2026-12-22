using Microsoft.CodeAnalysis;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements;

public interface IPlacementStrategy
{
    internal char Separator
    {
        get;
    }

    internal string Root(string folder);

    internal string Address(INamedTypeSymbol namedTypeSymbol);

    internal string Segment(ConceptOptions conceptOptions);
}
