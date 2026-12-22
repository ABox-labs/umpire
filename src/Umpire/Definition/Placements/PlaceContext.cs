using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Placements;

public sealed record PlaceContext(string Folder, int Count, IReadOnlyList<INamedTypeSymbol> Strangers);
