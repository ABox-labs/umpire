using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public sealed record AppType(INamedTypeSymbol Symbol, string File);
