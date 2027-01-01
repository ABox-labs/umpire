using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Connections;

internal sealed record NamedType(INamedTypeSymbol Source, ITypeSymbol Type, int Position);
