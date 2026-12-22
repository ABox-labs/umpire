using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.App.Features.Compilations.Infrastructure.Generators;

internal sealed class SourceGeneration
{
    public ProjectCompilation Run(CSharpCompilation compilation, CSharpCommandLineArguments arguments)
    {
        ImmutableArray<ISourceGenerator> generators = arguments.ResolveAnalyzerReferences(new AnalyzerLoader())
            .SelectMany(reference => reference.GetGenerators(LanguageNames.CSharp))
            .ToImmutableArray();
        ImmutableArray<AdditionalText> additionalTexts = arguments.AdditionalFiles
            .Select(file => (AdditionalText)new AdditionalFile(file.Path))
            .ToImmutableArray();
        AnalyzerConfigSet analyzerConfigSet = AnalyzerConfigSet.Create(arguments.AnalyzerConfigPaths.Select(path => AnalyzerConfig.Parse(File.ReadAllText(path), path)).ToArray());
        GeneratorDriver generatorDriver = CSharpGeneratorDriver.Create(generators, additionalTexts, arguments.ParseOptions, new ConfigOptionsProvider(analyzerConfigSet))
            .RunGeneratorsAndUpdateCompilation(compilation, out Compilation generatedCompilation, out ImmutableArray<Diagnostic> _);
        return new ProjectCompilation((CSharpCompilation)generatedCompilation, generatorDriver.GetRunResult().GeneratedTrees);
    }
}
