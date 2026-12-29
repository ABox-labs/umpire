using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Architectures.Walk;

public sealed class TypeUses
{
    private readonly SourceTypes sourceTypes;
    private readonly ConcurrentDictionary<INamedTypeSymbol, IReadOnlyList<TypeUse>> byOwner = new(SymbolEqualityComparer.Default);

    internal TypeUses(SourceTypes sourceTypes)
    {
        this.sourceTypes = sourceTypes;
    }

    public IReadOnlyList<TypeUse> From(INamedTypeSymbol owner)
    {
        return byOwner.GetOrAdd(owner, _ => owner.DeclaringSyntaxReferences.SelectMany(syntaxReference => Walk(owner, syntaxReference)).ToArray());
    }

    private IEnumerable<TypeUse> Walk(INamedTypeSymbol owner, SyntaxReference syntaxReference)
    {
        SemanticModel semanticModel = sourceTypes.Compilation(owner)!.GetSemanticModel(syntaxReference.SyntaxTree);
        Signatures signatures = new(semanticModel);
        foreach(ExpressionSyntax expressionSyntax in syntaxReference.GetSyntax().DescendantNodes().OfType<ExpressionSyntax>())
        {
            foreach(INamedTypeSymbol used in Types(semanticModel, expressionSyntax).SelectMany(NamedTypes).Select(Source).Where(used => !IsInside(used, owner)))
            {
                yield return new TypeUse(owner, used, expressionSyntax.GetLocation().InSourceFile(), signatures.IsExposed(expressionSyntax), signatures.IsInherited(expressionSyntax));
            }
        }
    }

    private INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        return sourceTypes.Source(namedTypeSymbol.OriginalDefinition);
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
