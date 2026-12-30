using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Walk;

public sealed record TypeUses(ILookup<INamedTypeSymbol, TypeUse> ByOwner);
