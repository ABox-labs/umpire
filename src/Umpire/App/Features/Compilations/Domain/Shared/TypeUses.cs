using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Umpire.App.Features.Compilations.Domain.Shared;

internal sealed class TypeUses(IReadOnlyList<CSharpCompilation> compilations)
{
    public ILookup<INamedTypeSymbol, Location> Of(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.DeclaringSyntaxReferences
            .SelectMany(syntaxReference => syntaxReference.GetSyntax().DescendantNodes().OfType<SimpleNameSyntax>())
            .Where(node => Used(node) is not null)
            .ToLookup<SimpleNameSyntax, INamedTypeSymbol, Location>(node => Used(node)!, node => node.GetLocation(), SymbolEqualityComparer.Default);
    }

    private INamedTypeSymbol? Used(SyntaxNode node)
    {
        CSharpCompilation compilation = compilations.First(compilation => compilation.ContainsSyntaxTree(node.SyntaxTree));
        return (compilation.GetSemanticModel(node.SyntaxTree).GetSymbolInfo(node).Symbol as INamedTypeSymbol)?.OriginalDefinition;
    }
}
