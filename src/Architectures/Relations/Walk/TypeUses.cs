using System.Runtime.CompilerServices;
using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Architectures.Relations.Walk;

internal sealed class TypeUses(TypeContext subject)
{
    private static readonly ConditionalWeakTable<TypeContext, IReadOnlyList<TypeUse>> walked = new();

    public IReadOnlyList<TypeUse> Read()
    {
        return walked.GetValue(subject, _ => subject.NamedTypeSymbol.DeclaringSyntaxReferences.SelectMany(Walk).ToArray());
    }

    private IEnumerable<TypeUse> Walk(SyntaxReference syntaxReference)
    {
        SemanticModel semanticModel = subject.Compilation.GetSemanticModel(syntaxReference.SyntaxTree);
        Signatures signatures = new(semanticModel);
        foreach(ExpressionSyntax expressionSyntax in syntaxReference.GetSyntax().DescendantNodes().OfType<ExpressionSyntax>())
        {
            foreach(TypeContext used in Types(semanticModel, expressionSyntax).SelectMany(NamedTypes).Select(Used).OfType<TypeContext>())
            {
                yield return new TypeUse(subject, used, expressionSyntax.GetLocation(), signatures.IsExposed(expressionSyntax), signatures.IsInherited(expressionSyntax));
            }
        }
    }

    private TypeContext? Used(INamedTypeSymbol namedTypeSymbol)
    {
        INamedTypeSymbol source = subject.ConceptMap.Source(namedTypeSymbol.OriginalDefinition);
        return subject.ConceptMap.Of(source) is Place place && !IsInside(source, subject.NamedTypeSymbol) ? new TypeContext(source, place, subject.ConceptMap) : null;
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
