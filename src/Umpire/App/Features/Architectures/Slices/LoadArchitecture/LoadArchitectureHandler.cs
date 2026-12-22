using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Umpire.App.Plugins.Messages;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed class LoadArchitectureHandler: RequestHandler<LoadArchitectureRequest, Architecture>
{
    public override Task<Architecture> HandleAsync(LoadArchitectureRequest request, CancellationToken cancellationToken)
    {
        CSharpCompilation compilation = request.Compilations.Single(HasArchitecture);
        using MemoryStream memoryStream = new();
        EmitResult emitResult = compilation.Emit(memoryStream, cancellationToken: cancellationToken);
        if(!emitResult.Success)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, emitResult.Diagnostics));
        }
        memoryStream.Position = 0;
        Assembly assembly = new AssemblyLoadContext(compilation.AssemblyName).LoadFromStream(memoryStream);
        Type type = assembly.GetTypes().Single(type => type.IsSubclassOf(typeof(Architecture)) && !type.IsAbstract);
        return Task.FromResult((Architecture)Activator.CreateInstance(type)!);
    }

    private bool HasArchitecture(CSharpCompilation compilation)
    {
        return compilation.GetSymbolsWithName(_ => true, SymbolFilter.Type)
            .OfType<INamedTypeSymbol>()
            .Any(namedTypeSymbol => namedTypeSymbol.BaseType?.ToDisplayString() == typeof(Architecture).FullName);
    }
}
