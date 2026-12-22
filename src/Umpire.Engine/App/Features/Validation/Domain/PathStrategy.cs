using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Umpire.Definition.Placements;

namespace Umpire.Engine.App.Features.Validation.Domain;

internal static class PathStrategy
{
    public static ConceptMap Map(Placement placement, CSharpCompilation compilation, string folder)
    {
        Dictionary<INamedTypeSymbol, Type> concepts = new Dictionary<INamedTypeSymbol, Type>(SymbolEqualityComparer.Default);
        foreach (Placement child in placement.Children)
        {
            Type concept = child.Type!;
            string conceptFolder = Path.Combine(folder, concept.Name) + Path.DirectorySeparatorChar;
            foreach (SyntaxTree syntaxTree in compilation.SyntaxTrees.Where(tree => tree.FilePath.StartsWith(conceptFolder, StringComparison.Ordinal)))
            {
                SemanticModel semanticModel = compilation.GetSemanticModel(syntaxTree);
                foreach (BaseTypeDeclarationSyntax declaration in syntaxTree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
                {
                    concepts[semanticModel.GetDeclaredSymbol(declaration)!] = concept;
                }
            }
        }
        return new ConceptMap(concepts);
    }
}
