using ABox.Umpire.Plugins.Settings;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;

namespace ABox.Umpire.Architectures.LoadArchitecture;

internal sealed class ArchitectureFinder(Solution solution, IReadOnlyList<Compilation> compilations)
{
    public async Task<INamedTypeSymbol> FindAsync(string architecture, CancellationToken cancellationToken)
    {
        string[] parts = architecture.Split(',', 2, StringSplitOptions.TrimEntries);
        INamedTypeSymbol? baseType = compilations.Select(compilation => compilation.GetTypeByMetadataName(typeof(Architecture).FullName!)).FirstOrDefault(namedTypeSymbol => namedTypeSymbol is not null);
        IEnumerable<INamedTypeSymbol> architectures = baseType is null ? [] : await SymbolFinder.FindDerivedClassesAsync(baseType, solution, cancellationToken: cancellationToken);
        INamedTypeSymbol[] namedTypeSymbols = architectures
            .Where(namedTypeSymbol => !namedTypeSymbol.IsAbstract && HasName(namedTypeSymbol, parts[0]))
            .Where(namedTypeSymbol => parts.Length == 1 || namedTypeSymbol.ContainingAssembly.Name == parts[1])
            .ToArray();
        return namedTypeSymbols.Length == 1
            ? namedTypeSymbols[0]
            : throw new SettingsException($"umpire.architecture: {architecture} cannot load. It must name one architecture type of the projects or their packages.");
    }

    private bool HasName(INamedTypeSymbol namedTypeSymbol, string name)
    {
        return namedTypeSymbol.Name == name || namedTypeSymbol.ToDisplayString() == name;
    }
}
