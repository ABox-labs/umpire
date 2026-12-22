using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.Definition.Placements;

internal sealed class PathStrategy
{
    public ConceptMap Map(Placement placement, ProjectCompilation projectCompilation)
    {
        Dictionary<INamedTypeSymbol, Type> concepts = new(SymbolEqualityComparer.Default);
        foreach(Placement child in placement.Children)
        {
            Type concept = child.Type!;
            string conceptFolder = Path.Combine(projectCompilation.Folder, concept.Name) + Path.DirectorySeparatorChar;
            foreach(SyntaxTree syntaxTree in projectCompilation.Compilation.SyntaxTrees.Where(tree => tree.FilePath.StartsWith(conceptFolder, StringComparison.Ordinal)))
            {
                SemanticModel semanticModel = projectCompilation.Compilation.GetSemanticModel(syntaxTree);
                foreach(BaseTypeDeclarationSyntax declaration in syntaxTree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
                {
                    concepts[semanticModel.GetDeclaredSymbol(declaration)!] = concept;
                }
            }
        }
        return new ConceptMap(concepts);
    }
}
