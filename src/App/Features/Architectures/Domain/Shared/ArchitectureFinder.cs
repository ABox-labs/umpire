using ABox.Umpire.App.Plugins.Settings.Domain.Shared;
using ABox.Umpire.Definition.Architectures;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Architectures.Domain.Shared;

internal sealed class ArchitectureFinder(IReadOnlyList<Compilation> compilations)
{
    public INamedTypeSymbol Find(string architecture)
    {
        string[] parts = architecture.Split(',', 2, StringSplitOptions.TrimEntries);
        INamedTypeSymbol[] namedTypeSymbols = ProjectTypes()
            .Concat(PackageTypes())
            .Where(namedTypeSymbol => parts.Length == 1 || namedTypeSymbol.ContainingAssembly.Name == parts[1])
            .Where(namedTypeSymbol => HasName(namedTypeSymbol, parts[0]) && IsArchitecture(namedTypeSymbol))
            .ToArray();
        return namedTypeSymbols.Length == 1
            ? namedTypeSymbols[0]
            : throw new SettingsException($"umpire.architecture: {architecture} cannot load. It must name one architecture type of the projects or their packages.");
    }

    private IEnumerable<INamedTypeSymbol> ProjectTypes()
    {
        return compilations
            .SelectMany(compilation => compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type))
            .OfType<INamedTypeSymbol>();
    }

    private IEnumerable<INamedTypeSymbol> PackageTypes()
    {
        return compilations
            .SelectMany(compilation => compilation.SourceModule.ReferencedAssemblySymbols)
            .Where(assemblySymbol => !IsProject(assemblySymbol) && UsesUmpire(assemblySymbol))
            .DistinctBy(assemblySymbol => assemblySymbol.Name)
            .SelectMany(assemblySymbol => Types(assemblySymbol.GlobalNamespace));
    }

    private bool IsProject(IAssemblySymbol assemblySymbol)
    {
        return compilations.Any(compilation => compilation.AssemblyName == assemblySymbol.Name);
    }

    private bool UsesUmpire(IAssemblySymbol assemblySymbol)
    {
        string umpire = typeof(Architecture).Assembly.GetName().Name!;
        return assemblySymbol.Modules.SelectMany(moduleSymbol => moduleSymbol.ReferencedAssemblies).Any(assemblyIdentity => assemblyIdentity.Name == umpire);
    }

    private IEnumerable<INamedTypeSymbol> Types(INamespaceOrTypeSymbol namespaceOrTypeSymbol)
    {
        INamespaceOrTypeSymbol[] members = namespaceOrTypeSymbol.GetMembers().OfType<INamespaceOrTypeSymbol>().ToArray();
        return members.OfType<INamedTypeSymbol>().Concat(members.SelectMany(Types));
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
