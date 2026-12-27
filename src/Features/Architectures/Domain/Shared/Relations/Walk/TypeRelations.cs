using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Architectures.Relations.Walk;

internal sealed class TypeRelations(TypeContext subject)
{
    private static readonly ConditionalWeakTable<TypeContext, IReadOnlyList<TypeRelation>> walked = new();

    public IReadOnlyList<TypeRelation> Read()
    {
        return walked.GetValue(subject, _ => subject.NamedTypeSymbol.DeclaringSyntaxReferences.SelectMany(Walk).ToArray());
    }

    private IEnumerable<TypeRelation> Walk(SyntaxReference syntaxReference)
    {
        SemanticModel semanticModel = subject.Compilation.GetSemanticModel(syntaxReference.SyntaxTree);
        Signatures signatures = new(semanticModel);
        foreach(ExpressionSyntax expressionSyntax in syntaxReference.GetSyntax().DescendantNodes().OfType<ExpressionSyntax>())
        {
            foreach(TypeContext used in Types(semanticModel, expressionSyntax).SelectMany(NamedTypes).Select(Used).OfType<TypeContext>())
            {
                yield return new TypeRelation(subject, used, expressionSyntax.GetLocation().InSourceFile(), signatures.IsExposed(expressionSyntax), signatures.IsInherited(expressionSyntax));
            }
        }
    }

    private TypeContext? Used(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol source = subject.ConceptMap.Source(namedTypeSymbol.OriginalDefinition);
        return IsInside(source, subject.NamedTypeSymbol) ? null : new TypeContext(source, subject.ConceptMap.Of(source) ?? subject.ConceptMap.Root, subject.ConceptMap);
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
}
