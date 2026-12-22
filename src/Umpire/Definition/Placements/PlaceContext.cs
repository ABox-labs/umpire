using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Placements;

public sealed record PlaceContext(Placement Placement, string Address, Location Location, int Count, IReadOnlyList<INamedTypeSymbol> Types, IReadOnlyList<INamedTypeSymbol> Strangers)
{
    public string Concept => Placement.Concept!.GetType().Name;
}
