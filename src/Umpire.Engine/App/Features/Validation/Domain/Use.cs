using Microsoft.CodeAnalysis;

namespace Umpire.Engine.App.Features.Validation.Domain;

internal sealed record Use(INamedTypeSymbol NamedTypeSymbol, Location Location);
