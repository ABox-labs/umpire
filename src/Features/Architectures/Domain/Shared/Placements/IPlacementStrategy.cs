using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public interface IPlacementStrategy
{
    char Separator
    {
        get;
    }

    string Address(INamedTypeSymbol namedTypeSymbol, string file, string folder);

    bool IsInRoot(string address);

    string Segment(ConceptOptions conceptOptions);

    Location Locate(string address, string folder);
}
