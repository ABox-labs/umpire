using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Architectures.Symbols;

internal static class SourceFiles
{
    public static string? SourceFile(this SyntaxTree syntaxTree)
    {
        DirectiveTriviaSyntax? directive = ((CSharpSyntaxNode)syntaxTree.GetRoot()).GetFirstDirective(trivia => trivia is PragmaChecksumDirectiveTriviaSyntax);
        return (directive as PragmaChecksumDirectiveTriviaSyntax)?.File.ValueText;
    }

    public static Location SourceLocation(this INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.Locations[0].InSourceFile();
    }

    public static Location InSourceFile(this Location location)
    {
        if(location.SourceTree?.SourceFile() is not string sourceFile)
        {
            return location;
        }
        FileLinePositionSpan mapped = location.GetMappedLineSpan();
        return Location.Create(sourceFile, location.SourceSpan, mapped.Path == sourceFile ? mapped.Span : default);
    }
}
