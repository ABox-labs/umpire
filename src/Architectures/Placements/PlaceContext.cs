using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

public sealed record PlaceContext(Placement Placement, string Address, Location Location, int Count, IReadOnlyList<INamedTypeSymbol> Types, IReadOnlyList<INamedTypeSymbol> Strangers): IRuleContext
{
    public string ConceptName => Placement.Concept!.GetType().Name;

    public string Name => Address;
}
