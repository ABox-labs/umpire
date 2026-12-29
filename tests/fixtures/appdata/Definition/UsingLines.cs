using ABox.Umpire.Architectures;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AppData.Definition;

public sealed class UsingLines(AppModel appModel)
{
    private readonly ILookup<SyntaxTree, UsingLine> byFile = appModel.Types
        .SelectMany(type => type.DeclaringSyntaxReferences)
        .Select(syntaxReference => syntaxReference.SyntaxTree)
        .Distinct()
        .SelectMany(syntaxTree => syntaxTree.GetRoot().DescendantNodes().OfType<UsingDirectiveSyntax>())
        .Where(usingDirective => usingDirective.Name is not null)
        .ToLookup(usingDirective => usingDirective.SyntaxTree, usingDirective => new UsingLine(usingDirective.Name!.ToString(), usingDirective.GetLocation()));

    public IEnumerable<UsingLine> Of(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.DeclaringSyntaxReferences.SelectMany(syntaxReference => byFile[syntaxReference.SyntaxTree]);
    }
}
