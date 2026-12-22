using Microsoft.CodeAnalysis;

namespace Umpire.App.Plugins.Compilations.Domain;

internal sealed record Use(INamedTypeSymbol NamedTypeSymbol, Location Location);
