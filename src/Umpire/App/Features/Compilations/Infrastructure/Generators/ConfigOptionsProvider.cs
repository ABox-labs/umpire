using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Umpire.App.Features.Compilations.Infrastructure.Generators;

internal sealed class ConfigOptionsProvider(AnalyzerConfigSet analyzerConfigSet): AnalyzerConfigOptionsProvider
{
    public override AnalyzerConfigOptions GlobalOptions => new ConfigOptions(analyzerConfigSet.GlobalConfigOptions.AnalyzerOptions);

    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree)
    {
        return new ConfigOptions(analyzerConfigSet.GetOptionsForSourcePath(tree.FilePath).AnalyzerOptions);
    }

    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile)
    {
        return new ConfigOptions(analyzerConfigSet.GetOptionsForSourcePath(textFile.Path).AnalyzerOptions);
    }
}
