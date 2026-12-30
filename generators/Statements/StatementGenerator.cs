using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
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
        context.RegisterSourceOutput(words.Where(word => !word.IsTrait), WriteStep);
        IncrementalValuesProvider<ArchitectureClass> architectures = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) => node is ClassDeclarationSyntax type && type.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.PartialKeyword)),
            ReadArchitecture).SelectMany((read, _) => read);
        context.RegisterSourceOutput(architectures.Collect().Combine(words.Where(word => word.IsTrait).Collect()), (output, read) => WriteTraits(output, read.Left, read.Right));
        IncrementalValuesProvider<TypeMethod> typeMethods = context.SyntaxProvider.CreateSyntaxProvider(
                (node, _) => node is MethodDeclarationSyntax { Parent: ClassDeclarationSyntax } method && new TypeMethod(method).IsStep,
                (syntax, _) => new TypeMethod((MethodDeclarationSyntax)syntax.Node));
        context.RegisterSourceOutput(typeMethods, (output, typeMethod) => output.AddSource(typeMethod.FileName, typeMethod.Write()));
    }

    private ImmutableArray<Word> Read(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        INamedTypeSymbol namedTypeSymbol = (INamedTypeSymbol)context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken)!;
        return Closed(namedTypeSymbol, context.SemanticModel.Compilation).Select(type => new WordReader(type).Read()).OfType<Word>().ToImmutableArray();
    }

    private IEnumerable<INamedTypeSymbol> Closed(INamedTypeSymbol namedTypeSymbol, Compilation compilation)
    {
        if(!namedTypeSymbol.IsGenericType)
        {
            return [namedTypeSymbol];
        }
        bool isForEachContext = namedTypeSymbol.TypeParameters.Length == 1 && namedTypeSymbol.BaseType!.TypeArguments.Contains(namedTypeSymbol.TypeParameters[0], SymbolEqualityComparer.Default);
        return isForEachContext ? contexts.Select(name => compilation.GetTypeByMetadataName(name)).OfType<INamedTypeSymbol>().Select(context => namedTypeSymbol.Construct(context)) : [];
    }

    private ImmutableArray<ArchitectureClass> ReadArchitecture(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        INamedTypeSymbol namedTypeSymbol = (INamedTypeSymbol)context.SemanticModel.GetDeclaredSymbol(context.Node, cancellationToken)!;
        INamedTypeSymbol type = namedTypeSymbol;
        while(!type.IsArchitecture() && type.BaseType is INamedTypeSymbol baseType)
        {
            type = baseType;
        }
        if(!type.IsArchitecture())
        {
            return [];
        }
        INamespaceSymbol namespaceSymbol = namedTypeSymbol.ContainingNamespace;
        return [new ArchitectureClass(namedTypeSymbol.Name, namespaceSymbol.IsGlobalNamespace ? string.Empty : namespaceSymbol.ToDisplayString(), namedTypeSymbol.IsSealed)];
    }

    private void WriteStep(SourceProductionContext context, Word word)
    {
        context.AddSource($"{(word.IsForPlaces ? "Place" : "Type")}Step.{word.Name}.g.cs", new StepWriter().Write(word));
    }

    private void WriteTraits(SourceProductionContext context, ImmutableArray<ArchitectureClass> architectures, ImmutableArray<Word> traits)
    {
        if(traits.IsEmpty)
        {
            return;
        }
        foreach(ArchitectureClass architecture in architectures.Distinct())
        {
            context.AddSource($"{architecture.NamespaceName}.{architecture.Name}.Traits.g.cs", new TraitWriter(architecture).Write(traits));
        }
    }
}
