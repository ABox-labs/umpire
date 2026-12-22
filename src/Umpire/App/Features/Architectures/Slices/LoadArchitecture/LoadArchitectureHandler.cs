using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Plugins.Messages;
using Umpire.App.Plugins.Settings.Domain.Shared;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed class LoadArchitectureHandler: RequestHandler<LoadArchitectureRequest, Architecture>
{
    public override Task<Architecture> HandleAsync(LoadArchitectureRequest request, CancellationToken cancellationToken)
    {
        string[] parts = request.Architecture.Split(',', 2, StringSplitOptions.TrimEntries);
        CSharpCompilation[] compilations = request.Compilations.Where(compilation => parts.Length == 1 || compilation.AssemblyName == parts[1]).ToArray();
        INamedTypeSymbol[] namedTypeSymbols = compilations
            .SelectMany(compilation => compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type))
            .OfType<INamedTypeSymbol>()
            .Where(namedTypeSymbol => (namedTypeSymbol.Name == parts[0] || namedTypeSymbol.ToDisplayString() == parts[0]) && !namedTypeSymbol.IsAbstract && IsArchitecture(namedTypeSymbol))
            .ToArray();
        if(namedTypeSymbols.Length != 1)
        {
            throw new SettingsException($"umpire.architecture: {request.Architecture} cannot load. It must name one architecture type of the projects.");
        }
        CSharpCompilation compilation = compilations.First(compilation => SymbolEqualityComparer.Default.Equals(compilation.Assembly, namedTypeSymbols[0].ContainingAssembly));
        using MemoryStream memoryStream = new();
        EmitResult emitResult = compilation.Emit(memoryStream, cancellationToken: cancellationToken);
        if(!emitResult.Success)
        {
            throw new BuildException($"The architecture project {compilation.AssemblyName} has compile errors.{Environment.NewLine}{string.Join(Environment.NewLine, emitResult.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error))}");
        }
        memoryStream.Position = 0;
        Assembly assembly = new AssemblyLoadContext(compilation.AssemblyName).LoadFromStream(memoryStream);
        Type type = assembly.GetType(MetadataName(namedTypeSymbols[0])) ?? throw new SettingsException($"umpire.architecture: {request.Architecture} cannot load.");
        return Task.FromResult((Architecture)Activator.CreateInstance(type)!);
    }

    private string MetadataName(INamedTypeSymbol namedTypeSymbol)
    {
        return namedTypeSymbol.ContainingType is not null
            ? MetadataName(namedTypeSymbol.ContainingType) + "+" + namedTypeSymbol.MetadataName
            : namedTypeSymbol.ContainingNamespace.IsGlobalNamespace ? namedTypeSymbol.MetadataName : namedTypeSymbol.ContainingNamespace.ToDisplayString() + "." + namedTypeSymbol.MetadataName;
    }

    private bool IsArchitecture(INamedTypeSymbol namedTypeSymbol)
    {
        for(INamedTypeSymbol? baseType = namedTypeSymbol.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            if(baseType.ToDisplayString() == typeof(Architecture).FullName)
            {
                return true;
            }
        }
        return false;
    }
}
