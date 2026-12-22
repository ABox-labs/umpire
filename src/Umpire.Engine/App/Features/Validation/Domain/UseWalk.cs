using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Umpire.Engine.App.Features.Validation.Domain;

internal static class UseWalk
{
    public static IEnumerable<Use> Of(INamedTypeSymbol namedTypeSymbol, CSharpCompilation compilation)
    {
        foreach (SyntaxReference syntaxReference in namedTypeSymbol.DeclaringSyntaxReferences)
        {
            SemanticModel semanticModel = compilation.GetSemanticModel(syntaxReference.SyntaxTree);
            foreach (SyntaxNode node in syntaxReference.GetSyntax().DescendantNodes())
            {
                if (semanticModel.GetSymbolInfo(node).Symbol is INamedTypeSymbol used)
                {
                    yield return new Use(used.OriginalDefinition, node.GetLocation());
                }
            }
        }
    }
}
