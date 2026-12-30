using ABox.Umpire.Architectures;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AppData.Definition;

public sealed record UsingLinesQuery: IQuery<UsingLines>
{
    public UsingLines Run(AppModel appModel)
    {
        return new UsingLines(appModel.Get(new AppTypesQuery()).All
            .SelectMany(type => Lines(type.Symbol).Select(usingLine => new { type.Symbol, UsingLine = usingLine }))
            .ToLookup(line => line.Symbol, line => line.UsingLine, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default));
    }

    private IEnumerable<UsingLine> Lines(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.DeclaringSyntaxReferences
            .SelectMany(syntaxReference => syntaxReference.SyntaxTree.GetRoot().DescendantNodes().OfType<UsingDirectiveSyntax>())
            .Where(usingDirective => usingDirective.Name is not null)
            .Select(usingDirective => new UsingLine(usingDirective.Name!.ToString(), usingDirective.GetLocation()));
    }
}
