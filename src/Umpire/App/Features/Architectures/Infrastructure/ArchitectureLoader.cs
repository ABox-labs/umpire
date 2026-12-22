using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Emit;
using Umpire.App.Features.Compilations.Domain.Shared;

namespace Umpire.App.Features.Architectures.Infrastructure;

internal sealed class ArchitectureLoader(IReadOnlyList<Compilation> compilations)
{
    public Assembly Load(Compilation compilation)
    {
        AssemblyLoadContext assemblyLoadContext = new(compilation.AssemblyName);
        assemblyLoadContext.Resolving += Resolve;
        return Load(assemblyLoadContext, compilation);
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
}
