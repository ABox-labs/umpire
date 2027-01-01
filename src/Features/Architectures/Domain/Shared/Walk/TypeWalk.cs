using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Architectures.Walk;

internal sealed class TypeWalk(Solution solution, IReadOnlyList<RelationTrait> relationTraits, INamedTypeSymbol owner)
{
    private sealed record Use(INamedTypeSymbol Type, Location Location, HashSet<RelationTrait> Traits);

    public IEnumerable<TypeUse> Read()
    {
        return owner.DeclaringSyntaxReferences.SelectMany(Walk)
            .GroupBy(use => use.Type, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default)
            .SelectMany(uses => uses.GroupBy(use => use.Traits, use => use.Location, (traits, locations) => new TypeUse(owner, uses.Key, locations.ToArray(), traits), HashSet<RelationTrait>.CreateSetComparer()));
    }

    private IEnumerable<Use> Walk(SyntaxReference syntaxReference)
    {
        SemanticModel semanticModel = solution.Compilation(owner)!.GetSemanticModel(syntaxReference.SyntaxTree);
        foreach(ExpressionSyntax expressionSyntax in syntaxReference.GetSyntax().DescendantNodes().OfType<ExpressionSyntax>())
        {
            foreach(INamedTypeSymbol used in Types(semanticModel, expressionSyntax).SelectMany(NamedTypes).Select(Source).Where(used => !IsInside(used, owner)))
            {
                yield return new Use(used, expressionSyntax.GetLocation().InSourceFile(), Traits(new SyntaxContext(expressionSyntax, semanticModel)));
            }
        }
    }

    private HashSet<RelationTrait> Traits(SyntaxContext context)
    {
        return relationTraits.Where(relationTrait => relationTrait.Check(context)).ToHashSet();
    }

    private INamedTypeSymbol Source(INamedTypeSymbol namedTypeSymbol)
    {
        return solution.Source(namedTypeSymbol.OriginalDefinition);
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
