using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Umpire.Definition.Architectures;

namespace Umpire.Engine.App.Features.Validation.Infrastructure;

internal static class ArchitectureLoader
{
    public static Architecture Load(CSharpCompilation compilation)
    {
        using MemoryStream memoryStream = new MemoryStream();
        EmitResult emitResult = compilation.Emit(memoryStream);
        if (!emitResult.Success)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, emitResult.Diagnostics));
        }
        memoryStream.Position = 0;
        Assembly assembly = new AssemblyLoadContext(compilation.AssemblyName).LoadFromStream(memoryStream);
        Type type = assembly.GetTypes().Single(type => type.IsSubclassOf(typeof(Architecture)) && !type.IsAbstract);
        return (Architecture)Activator.CreateInstance(type)!;
    }
}
