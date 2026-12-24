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
            uses = subject.NamedTypeSymbol.DeclaringSyntaxReferences.SelectMany(syntaxReference => OnePerLine(Walk(subject, syntaxReference))).ToArray();
            typeUses.Add(subject.NamedTypeSymbol, uses);
        }
        return uses;
    }

    private IEnumerable<TypeUse> Walk(TypeContext subject, SyntaxReference syntaxReference)
    {
        SemanticModel semanticModel = compilations.First(compilation => compilation.ContainsSyntaxTree(syntaxReference.SyntaxTree)).GetSemanticModel(syntaxReference.SyntaxTree);
        foreach(ExpressionSyntax expressionSyntax in syntaxReference.GetSyntax().DescendantNodes().OfType<ExpressionSyntax>())
        {
            foreach(INamedTypeSymbol namedTypeSymbol in Types(semanticModel, expressionSyntax).SelectMany(NamedTypes))
            {
                if(conceptMap.Of(Source(namedTypeSymbol.OriginalDefinition)) is TypeContext used && !IsInside(used.NamedTypeSymbol, subject.NamedTypeSymbol))
                {
                    yield return new TypeUse(subject, used, expressionSyntax.GetLocation());
                }
            }
        }
    }

    private IEnumerable<ITypeSymbol?> Types(SemanticModel semanticModel, ExpressionSyntax expressionSyntax)
    {
        ISymbol? symbol = semanticModel.GetSymbolInfo(expressionSyntax).Symbol;
        return [symbol as ITypeSymbol ?? DeclaringType(symbol), ValueType(symbol), semanticModel.GetTypeInfo(expressionSyntax).Type];
    }

    private INamedTypeSymbol? DeclaringType(ISymbol? symbol)
    {
        return symbol?.ContainingType is { IsExtension: true } extension ? extension.ContainingType : symbol?.ContainingType;
    }

    private ITypeSymbol? ValueType(ISymbol? symbol)
    {
        return symbol switch
        {
            IMethodSymbol methodSymbol => methodSymbol.ReturnType,
            IPropertySymbol propertySymbol => propertySymbol.Type,
            IFieldSymbol fieldSymbol => fieldSymbol.Type,
            _ => null
        };
    }

    private IEnumerable<INamedTypeSymbol> NamedTypes(ITypeSymbol? typeSymbol)
    {
        return typeSymbol switch
        {
            IArrayTypeSymbol arrayTypeSymbol => NamedTypes(arrayTypeSymbol.ElementType),
            INamedTypeSymbol namedTypeSymbol => namedTypeSymbol.TypeArguments.SelectMany(NamedTypes).Prepend(namedTypeSymbol),
            _ => []
        };
    }

    private bool IsInside(INamedTypeSymbol? namedTypeSymbol, INamedTypeSymbol outer)
    {
        return namedTypeSymbol is not null && (SymbolEqualityComparer.Default.Equals(namedTypeSymbol, outer) || IsInside(namedTypeSymbol.ContainingType, outer));
    }

    private IEnumerable<TypeUse> OnePerLine(IEnumerable<TypeUse> uses)
    {
        return uses
            .GroupBy(typeUse => typeUse.Used)
            .SelectMany(group => Innermost(group).DistinctBy(typeUse => typeUse.Location.GetLineSpan().StartLinePosition.Line));
    }

    private IEnumerable<TypeUse> Innermost(IEnumerable<TypeUse> uses)
    {
        return uses.Where(typeUse => !uses.Any(other => other.Location.SourceSpan.Length < typeUse.Location.SourceSpan.Length && typeUse.Location.SourceSpan.Contains(other.Location.SourceSpan)));
    }

    private INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        Compilation? compilation = compilations.FirstOrDefault(compilation => compilation.AssemblyName == namedTypeSymbol.ContainingAssembly?.Name);
        return compilation is null || SymbolEqualityComparer.Default.Equals(compilation.Assembly, namedTypeSymbol.ContainingAssembly)
            ? namedTypeSymbol
            : DocumentationCommentId.GetFirstSymbolForDeclarationId(namedTypeSymbol.GetDocumentationCommentId()!, compilation) as INamedTypeSymbol ?? namedTypeSymbol;
    }
}
