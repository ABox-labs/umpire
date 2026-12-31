using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed record PlaceContent(Place Place, Location Location, IReadOnlyList<string> Places, IReadOnlyList<INamedTypeSymbol> Types, IReadOnlyList<INamedTypeSymbol> UnplacedTypes);
