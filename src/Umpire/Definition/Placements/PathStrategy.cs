using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Concepts;

namespace Umpire.Definition.Placements;

internal sealed class PathStrategy
{
    public ConceptMap Map(Placement placement, ProjectCompilation projectCompilation)
    {
        Dictionary<INamedTypeSymbol, Type> concepts = new(SymbolEqualityComparer.Default);
        foreach(Placement child in placement.Children)
        {
            Concept concept = child.Concept!;
            string conceptFolder = Path.Combine(projectCompilation.Folder, concept.Options().Folder) + Path.DirectorySeparatorChar;
            foreach(SyntaxTree syntaxTree in projectCompilation.Compilation.SyntaxTrees.Where(tree => tree.FilePath.StartsWith(conceptFolder, StringComparison.Ordinal)))
            {
                SemanticModel semanticModel = projectCompilation.Compilation.GetSemanticModel(syntaxTree);
                foreach(BaseTypeDeclarationSyntax declaration in syntaxTree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
                {
                    concepts[semanticModel.GetDeclaredSymbol(declaration)!] = concept.GetType();
                }
            }
        }
        return new ConceptMap(concepts);
    }
}
