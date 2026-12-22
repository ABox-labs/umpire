using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Emit;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Infrastructure;

internal sealed class ArchitectureLoader(IReadOnlyList<Compilation> compilations)
{
    public Architecture Load(INamedTypeSymbol namedTypeSymbol)
    {
        AssemblyLoadContext assemblyLoadContext = new(namedTypeSymbol.ContainingAssembly.Name);
        assemblyLoadContext.Resolving += Resolve;
        Assembly assembly = assemblyLoadContext.LoadFromAssemblyName(new AssemblyName(namedTypeSymbol.ContainingAssembly.Name));
        Type type = assembly.GetType(MetadataName(namedTypeSymbol), throwOnError: true)!;
        return (Architecture)Activator.CreateInstance(type)!;
    }

    private Assembly? Resolve(AssemblyLoadContext assemblyLoadContext, AssemblyName assemblyName)
    {
        Compilation? compilation = compilations.FirstOrDefault(compilation => compilation.AssemblyName == assemblyName.Name);
        return compilation is null ? null : Load(assemblyLoadContext, compilation);
    }

    private Assembly Load(AssemblyLoadContext assemblyLoadContext, Compilation compilation)
    {
        using MemoryStream memoryStream = new();
        EmitResult emitResult = compilation.Emit(memoryStream);
        if(!emitResult.Success)
        {
            throw new BuildException($"The architecture project {compilation.AssemblyName} has compile errors.{Environment.NewLine}{string.Join(Environment.NewLine, emitResult.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error))}");
        }
        memoryStream.Position = 0;
        return assemblyLoadContext.LoadFromStream(memoryStream);
    }

    private string MetadataName(INamedTypeSymbol namedTypeSymbol)
    {
        if(namedTypeSymbol.ContainingType is not null)
        {
            return MetadataName(namedTypeSymbol.ContainingType) + "+" + namedTypeSymbol.MetadataName;
        }
        INamespaceSymbol namespaceSymbol = namedTypeSymbol.ContainingNamespace;
        return namespaceSymbol.IsGlobalNamespace ? namedTypeSymbol.MetadataName : namespaceSymbol.ToDisplayString() + "." + namedTypeSymbol.MetadataName;
    }
}
