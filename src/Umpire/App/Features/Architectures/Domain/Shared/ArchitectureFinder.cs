using Microsoft.CodeAnalysis;
using Umpire.App.Plugins.Settings.Domain.Shared;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Domain.Shared;

internal sealed class ArchitectureFinder(IReadOnlyList<Compilation> compilations)
{
    public INamedTypeSymbol Find(string architecture)
    {
        string[] parts = architecture.Split(',', 2, StringSplitOptions.TrimEntries);
        INamedTypeSymbol[] namedTypeSymbols = compilations
            .Where(compilation => parts.Length == 1 || compilation.AssemblyName == parts[1])
            .SelectMany(compilation => compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type))
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => HasName(namedTypeSymbol, parts[0]) && IsArchitecture(namedTypeSymbol))
            .ToArray();
        return namedTypeSymbols.Length == 1
            ? namedTypeSymbols[0]
            : throw new SettingsException($"umpire.architecture: {architecture} cannot load. It must name one architecture type of the projects.");
    }

    private bool HasName(INamedTypeSymbol namedTypeSymbol, string name)
    {
        return namedTypeSymbol.Name == name || namedTypeSymbol.ToDisplayString() == name;
    }

    private bool IsArchitecture(INamedTypeSymbol namedTypeSymbol)
    {
        return !namedTypeSymbol.IsAbstract && BaseTypes(namedTypeSymbol).Any(baseType => baseType.ToDisplayString() == typeof(Architecture).FullName);
    }

    private IEnumerable<INamedTypeSymbol> BaseTypes(INamedTypeSymbol namedTypeSymbol)
    {
        for(INamedTypeSymbol? baseType = namedTypeSymbol.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            yield return baseType;
        }
    }
}
