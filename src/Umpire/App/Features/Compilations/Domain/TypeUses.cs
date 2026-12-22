using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Umpire.App.Features.Compilations.Domain;

internal sealed class TypeUses(CSharpCompilation compilation)
{
    public ILookup<INamedTypeSymbol, Location> Of(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.DeclaringSyntaxReferences
            .SelectMany(syntaxReference => syntaxReference.GetSyntax().DescendantNodes())
            .Where(node => Used(node) is not null)
            .ToLookup<SyntaxNode, INamedTypeSymbol, Location>(node => Used(node)!, node => node.GetLocation(), SymbolEqualityComparer.Default);
    }

    private INamedTypeSymbol? Used(SyntaxNode node)
    {
        return (compilation.GetSemanticModel(node.SyntaxTree).GetSymbolInfo(node).Symbol as INamedTypeSymbol)?.OriginalDefinition;
    }
}
