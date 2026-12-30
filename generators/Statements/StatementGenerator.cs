using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Generators.Statements;

[Generator]
public sealed class StatementGenerator: IIncrementalGenerator
{
    private const string TypeContext = "ABox.Umpire.Architectures.Relations.TypeContext";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<Word?> words = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) => node is RecordDeclarationSyntax { BaseList: not null },
            Read);
        context.RegisterSourceOutput(words, Write);
        IncrementalValuesProvider<TypeMethod> typeMethods = context.SyntaxProvider.CreateSyntaxProvider(
                (node, _) => node is MethodDeclarationSyntax { Parent: ClassDeclarationSyntax } method && new TypeMethod(method).IsStep,
                (syntax, _) => new TypeMethod((MethodDeclarationSyntax)syntax.Node));
        context.RegisterSourceOutput(typeMethods, (output, typeMethod) => output.AddSource(typeMethod.FileName, typeMethod.Write()));
    }

    private Word? Read(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        INamedTypeSymbol namedTypeSymbol = (INamedTypeSymbol)context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken)!;
        INamedTypeSymbol typeContext = context.SemanticModel.Compilation.GetTypeByMetadataName(TypeContext)!;
        return new WordReader(namedTypeSymbol.IsGenericType ? namedTypeSymbol.Construct(typeContext) : namedTypeSymbol).Read();
    }

    private void Write(SourceProductionContext context, Word? word)
    {
        if(word is null)
        {
            return;
        }
        if(word.BaseName == "Trait")
        {
            context.AddSource($"Architecture.{word.Name}.g.cs", new TraitWriter().Write(word));
            return;
        }
        if(word.ContextName is "" or TypeContext)
        {
            context.AddSource($"{word.Name}Step.g.cs", new StepWriter().Write(word));
        }
    }
}
