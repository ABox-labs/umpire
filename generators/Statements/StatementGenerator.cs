using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ABox.Umpire.Generators.Statements;

[Generator]
public sealed class StatementGenerator: IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<Word?> words = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) => node is RecordDeclarationSyntax { BaseList: not null },
            (syntaxContext, cancellationToken) => syntaxContext.SemanticModel.GetDeclaredSymbol(syntaxContext.Node, cancellationToken) is INamedTypeSymbol namedTypeSymbol ? new WordReader(namedTypeSymbol).Read() : null);
        context.RegisterSourceOutput(words, Write);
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
        if(word.ContextName is "" or "ABox.Umpire.Architectures.Relations.TypeContext")
        {
            context.AddSource($"{word.Name}Step.g.cs", new StepWriter().Write(word));
        }
    }
}
