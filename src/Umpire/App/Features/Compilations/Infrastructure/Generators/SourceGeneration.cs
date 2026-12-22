using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Umpire.App.Features.Compilations.Infrastructure.Generators;

internal sealed class SourceGeneration
{
    public CSharpCompilation Run(CSharpCompilation compilation, CSharpCommandLineArguments arguments)
    {
        AnalyzerLoader analyzerLoader = new();
        ImmutableArray<ISourceGenerator> generators = arguments.AnalyzerReferences
            .SelectMany(reference => new AnalyzerFileReference(reference.FilePath, analyzerLoader).GetGenerators(LanguageNames.CSharp))
            .ToImmutableArray();
        ImmutableArray<AdditionalText> additionalTexts = arguments.AdditionalFiles
            .Select(file => (AdditionalText)new AdditionalFile(file.Path))
            .ToImmutableArray();
        AnalyzerConfigSet analyzerConfigSet = AnalyzerConfigSet.Create(arguments.AnalyzerConfigPaths.Select(path => AnalyzerConfig.Parse(File.ReadAllText(path), path)).ToArray());
        GeneratorDriver generatorDriver = CSharpGeneratorDriver.Create(generators, additionalTexts, arguments.ParseOptions, new ConfigOptionsProvider(analyzerConfigSet));
        generatorDriver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation generatedCompilation, out ImmutableArray<Diagnostic> _);
        return (CSharpCompilation)generatedCompilation;
    }
}
