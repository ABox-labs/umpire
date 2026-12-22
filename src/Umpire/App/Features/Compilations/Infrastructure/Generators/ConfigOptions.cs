using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Umpire.App.Features.Compilations.Infrastructure.Generators;

internal sealed class ConfigOptions(ImmutableDictionary<string, string> options): AnalyzerConfigOptions
{
    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value)
    {
        return options.TryGetValue(key, out value);
    }
}
