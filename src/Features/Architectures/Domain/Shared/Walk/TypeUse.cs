using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Walk;

public sealed record TypeUse(INamedTypeSymbol Owner, INamedTypeSymbol Type, IReadOnlyList<Location> Locations, IReadOnlyCollection<RelationTrait> Traits);
