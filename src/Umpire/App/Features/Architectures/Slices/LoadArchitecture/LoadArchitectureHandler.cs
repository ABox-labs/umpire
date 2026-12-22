using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis.Emit;
using Umpire.App.Plugins.Messages;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Architectures.Slices.LoadArchitecture;

public sealed class LoadArchitectureHandler: RequestHandler<LoadArchitectureRequest, Architecture>
{
    public override Task<Architecture> HandleAsync(LoadArchitectureRequest request, CancellationToken cancellationToken)
    {
        using MemoryStream memoryStream = new();
        EmitResult emitResult = request.Compilation.Emit(memoryStream, cancellationToken: cancellationToken);
        if(!emitResult.Success)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, emitResult.Diagnostics));
        }
        memoryStream.Position = 0;
        Assembly assembly = new AssemblyLoadContext(request.Compilation.AssemblyName).LoadFromStream(memoryStream);
        Type type = assembly.GetTypes().Single(type => type.IsSubclassOf(typeof(Architecture)) && !type.IsAbstract);
        return Task.FromResult((Architecture)Activator.CreateInstance(type)!);
    }
}
