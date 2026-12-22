using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;

namespace Umpire.App.Features.Compilations.Infrastructure.Generators;

internal sealed class AnalyzerLoader(): AssemblyLoadContext("analyzers"), IAnalyzerAssemblyLoader
{
    private readonly List<string> dependencies = new();

    public void AddDependencyLocation(string fullPath)
    {
        dependencies.Add(fullPath);
    }

    public Assembly LoadFromPath(string fullPath)
    {
        return Assemblies.FirstOrDefault(assembly => assembly.Location == fullPath) ?? LoadFromAssemblyPath(fullPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        string? dependency = dependencies.FirstOrDefault(path => Path.GetFileNameWithoutExtension(path) == assemblyName.Name);
        return dependency is null ? null : LoadFromPath(dependency);
    }
}
