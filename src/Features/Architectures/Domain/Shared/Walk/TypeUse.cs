using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Walk;

public sealed record TypeUse(INamedTypeSymbol Owner, INamedTypeSymbol Type, Location Location, bool IsExposed, bool IsInherited);
