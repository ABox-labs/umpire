using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Umpire.Engine.App.Plugins.Compilations.Infrastructure;

internal static class CompilationReader
{
    public static CSharpCompilation Read(CSharpCommandLineArguments arguments)
    {
        IEnumerable<SyntaxTree> syntaxTrees = arguments.SourceFiles.Select(file => Parse(file.Path, arguments.ParseOptions));
        IEnumerable<MetadataReference> references = arguments.MetadataReferences.Select(reference => MetadataReference.CreateFromFile(reference.Reference));
        return CSharpCompilation.Create(arguments.CompilationName, syntaxTrees, references, arguments.CompilationOptions);
    }

    private static SyntaxTree Parse(string path, CSharpParseOptions parseOptions)
    {
        using FileStream fileStream = File.OpenRead(path);
        return CSharpSyntaxTree.ParseText(SourceText.From(fileStream), parseOptions, path);
    }
}
