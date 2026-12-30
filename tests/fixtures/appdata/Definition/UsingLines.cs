using Microsoft.CodeAnalysis;

namespace AppData.Definition;

public sealed record UsingLines(ILookup<INamedTypeSymbol, UsingLine> ByOwner);
