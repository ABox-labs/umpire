using Microsoft.CodeAnalysis;

namespace Umpire.App.Features.Compilations.Domain.Shared;

internal sealed record TypeUse(INamedTypeSymbol NamedTypeSymbol, Location Location);
