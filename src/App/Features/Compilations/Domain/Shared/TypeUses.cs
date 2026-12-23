using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.App.Features.Compilations.Domain.Shared;

internal sealed class TypeUses(IReadOnlyList<Compilation> compilations, ConceptMap conceptMap)
{
    private readonly Dictionary<INamedTypeSymbol, IReadOnlyList<TypeUse>> typeUses = new(SymbolEqualityComparer.Default);

    public IReadOnlyList<TypeUse> Of(TypeContext subject)
    {
        if(!typeUses.TryGetValue(subject.NamedTypeSymbol, out IReadOnlyList<TypeUse>? uses))
        {
            uses = subject.NamedTypeSymbol.DeclaringSyntaxReferences.SelectMany(syntaxReference => Walk(subject, syntaxReference)).ToArray();
            typeUses.Add(subject.NamedTypeSymbol, uses);
        }
        return uses;
    }

    private IEnumerable<TypeUse> Walk(TypeContext subject, SyntaxReference syntaxReference)
    {
        SemanticModel semanticModel = compilations.First(compilation => compilation.ContainsSyntaxTree(syntaxReference.SyntaxTree)).GetSemanticModel(syntaxReference.SyntaxTree);
        foreach(SimpleNameSyntax simpleNameSyntax in syntaxReference.GetSyntax().DescendantNodes().OfType<SimpleNameSyntax>())
        {
            if(semanticModel.GetSymbolInfo(simpleNameSyntax).Symbol is INamedTypeSymbol namedTypeSymbol && conceptMap.Of(Source(namedTypeSymbol.OriginalDefinition)) is TypeContext used)
            {
                yield return new TypeUse(subject, used, simpleNameSyntax.GetLocation());
            }
        }
    }

    private INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        Compilation? compilation = compilations.FirstOrDefault(compilation => compilation.AssemblyName == namedTypeSymbol.ContainingAssembly?.Name);
        return compilation is null || SymbolEqualityComparer.Default.Equals(compilation.Assembly, namedTypeSymbol.ContainingAssembly)
            ? namedTypeSymbol
            : DocumentationCommentId.GetFirstSymbolForDeclarationId(namedTypeSymbol.GetDocumentationCommentId()!, compilation) as INamedTypeSymbol ?? namedTypeSymbol;
    }
}
