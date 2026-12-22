using Microsoft.CodeAnalysis;

namespace Umpire.App.Features.Compilations.Domain.Shared;

internal sealed record TypeKey(string Assembly, string Name)
{
    public TypeKey(INamedTypeSymbol namedTypeSymbol)
        : this(namedTypeSymbol.OriginalDefinition.ContainingAssembly.Name, namedTypeSymbol.OriginalDefinition.ToDisplayString())
    {
    }
}
