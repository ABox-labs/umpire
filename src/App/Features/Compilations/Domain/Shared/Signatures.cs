using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.App.Features.Compilations.Domain.Shared;

internal sealed class Signatures(SemanticModel semanticModel)
{
    public bool IsExposed(ExpressionSyntax expressionSyntax)
    {
        return IsInSignature(expressionSyntax) && IsVisible(Member(expressionSyntax));
    }

    public bool IsInherited(ExpressionSyntax expressionSyntax)
    {
        return IsInSignature(expressionSyntax) && (InMember(expressionSyntax).Any(syntaxNode => syntaxNode is BaseListSyntax) || IsRequired(Member(expressionSyntax)));
    }

    private bool IsInSignature(ExpressionSyntax expressionSyntax)
    {
        return !InMember(expressionSyntax).Any(syntaxNode => syntaxNode
            is BlockSyntax
            or ArrowExpressionClauseSyntax
            or EqualsValueClauseSyntax
            or AccessorListSyntax
            or ArgumentListSyntax
            or AttributeListSyntax);
    }

    private IEnumerable<SyntaxNode> InMember(ExpressionSyntax expressionSyntax)
    {
        return expressionSyntax.Ancestors().TakeWhile(syntaxNode => syntaxNode is not MemberDeclarationSyntax);
    }

    private ISymbol? Member(ExpressionSyntax expressionSyntax)
    {
        MemberDeclarationSyntax memberDeclarationSyntax = expressionSyntax.Ancestors().OfType<MemberDeclarationSyntax>().First();
        return semanticModel.GetDeclaredSymbol(memberDeclarationSyntax is BaseFieldDeclarationSyntax field ? field.Declaration.Variables[0] : memberDeclarationSyntax);
    }

    private bool IsVisible(ISymbol? symbol)
    {
        return symbol is null or INamespaceSymbol
            || (symbol.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal && IsVisible(symbol.ContainingType));
    }

    private bool IsRequired(ISymbol? symbol)
    {
        return symbol is { IsOverride: true } || (symbol?.ContainingType is INamedTypeSymbol namedTypeSymbol && namedTypeSymbol.AllInterfaces
            .SelectMany(contract => contract.GetMembers())
            .Any(member => SymbolEqualityComparer.Default.Equals(namedTypeSymbol.FindImplementationForInterfaceMember(member), symbol)));
    }
}
