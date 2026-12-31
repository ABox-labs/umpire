using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Models;

public sealed record AppType(INamedTypeSymbol Symbol, string File);
