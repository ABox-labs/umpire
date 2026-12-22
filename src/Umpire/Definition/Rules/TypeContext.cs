using Microsoft.CodeAnalysis;

namespace Umpire.Definition.Rules;

public sealed record TypeContext(INamedTypeSymbol NamedTypeSymbol);
