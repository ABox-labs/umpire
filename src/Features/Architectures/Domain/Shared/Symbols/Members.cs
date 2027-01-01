using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Architectures.Symbols;

public static class Members
{
    public static bool IsInSignature(this SyntaxNode syntaxNode)
    {
        return !syntaxNode.InMember().Any(outer => outer
            is BlockSyntax
            or ArrowExpressionClauseSyntax
            or EqualsValueClauseSyntax
            or AccessorListSyntax
            or ArgumentListSyntax
            or AttributeListSyntax);
    }

    public static bool IsInBaseList(this SyntaxNode syntaxNode)
    {
        return syntaxNode.IsInSignature() && syntaxNode.InMember().Any(outer => outer is BaseListSyntax);
    }

    public static bool IsInConstructor(this SyntaxNode syntaxNode)
    {
        return syntaxNode.InMember().Any(outer => outer is ParameterListSyntax
            && outer.Parent is ConstructorDeclarationSyntax or ClassDeclarationSyntax or StructDeclarationSyntax);
    }

    public static ISymbol? MemberOf(this SemanticModel semanticModel, SyntaxNode syntaxNode)
    {
        MemberDeclarationSyntax memberDeclarationSyntax = syntaxNode.Ancestors().OfType<MemberDeclarationSyntax>().First();
        return semanticModel.GetDeclaredSymbol(memberDeclarationSyntax is BaseFieldDeclarationSyntax field ? field.Declaration.Variables[0] : memberDeclarationSyntax);
    }

    public static bool IsVisible(this ISymbol? symbol)
    {
        return symbol is null or INamespaceSymbol
            || (symbol.DeclaredAccessibility != Accessibility.Private && symbol.ContainingSymbol.IsVisible());
    }

    public static bool IsRequired(this ISymbol? symbol)
    {
        return symbol is { IsOverride: true } || (symbol?.ContainingType is INamedTypeSymbol namedTypeSymbol && namedTypeSymbol.AllInterfaces
            .SelectMany(contract => contract.GetMembers())
            .Any(member => SymbolEqualityComparer.Default.Equals(namedTypeSymbol.FindImplementationForInterfaceMember(member), symbol)));
    }

    private static IEnumerable<SyntaxNode> InMember(this SyntaxNode syntaxNode)
    {
        return syntaxNode.Ancestors().TakeWhile(outer => outer is not MemberDeclarationSyntax);
    }
}
