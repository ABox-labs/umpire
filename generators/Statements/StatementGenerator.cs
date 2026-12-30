using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Generators.Statements;

[Generator]
public sealed class StatementGenerator: IIncrementalGenerator
{
    private static readonly string[] contexts = ["ABox.Umpire.Architectures.Relations.TypeContext", "ABox.Umpire.Architectures.Placements.PlaceContext"];

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<Word> words = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) => node is RecordDeclarationSyntax { BaseList: not null },
            Read).SelectMany((read, _) => read);
        context.RegisterSourceOutput(words, Write);
        IncrementalValuesProvider<TypeMethod> typeMethods = context.SyntaxProvider.CreateSyntaxProvider(
                (node, _) => node is MethodDeclarationSyntax { Parent: ClassDeclarationSyntax } method && new TypeMethod(method).IsStep,
                (syntax, _) => new TypeMethod((MethodDeclarationSyntax)syntax.Node));
        context.RegisterSourceOutput(typeMethods, (output, typeMethod) => output.AddSource(typeMethod.FileName, typeMethod.Write()));
        IncrementalValuesProvider<RepeatMethod> repeatMethods = context.SyntaxProvider.CreateSyntaxProvider(
                (node, _) => node is MethodDeclarationSyntax { Parent: ClassDeclarationSyntax } method && new RepeatMethod(method).IsStep,
                (syntax, _) => new RepeatMethod((MethodDeclarationSyntax)syntax.Node));
        context.RegisterSourceOutput(repeatMethods, (output, repeatMethod) => output.AddSource(repeatMethod.FileName, repeatMethod.Write()));
    }

    private ImmutableArray<Word> Read(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        INamedTypeSymbol namedTypeSymbol = (INamedTypeSymbol)context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken)!;
        IEnumerable<INamedTypeSymbol> closed = namedTypeSymbol.IsGenericType
            ? contexts.Select(name => namedTypeSymbol.Construct(context.SemanticModel.Compilation.GetTypeByMetadataName(name)!))
            : [namedTypeSymbol];
        return closed.Select(type => new WordReader(type).Read()).OfType<Word>().ToImmutableArray();
    }

    private void Write(SourceProductionContext context, Word word)
    {
        if(word.BaseName == "Trait")
        {
            context.AddSource($"Architecture.{word.Name}.g.cs", new TraitWriter().Write(word));
            return;
        }
        context.AddSource($"{(word.IsForPlaces ? "Place" : "Type")}Step.{word.Name}.g.cs", new StepWriter().Write(word));
    }
}
