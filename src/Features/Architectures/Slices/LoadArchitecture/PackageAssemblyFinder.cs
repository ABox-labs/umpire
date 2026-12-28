using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.LoadArchitecture;

internal sealed class PackageAssemblyFinder(IReadOnlyList<Compilation> compilations)
{
    public string? Find(string name)
    {
        return FrameworkPaths(name)
            .Concat(ReferencePaths(name))
            .MaxBy(path => AssemblyName.GetAssemblyName(path).Version);
    }

    private IEnumerable<string> FrameworkPaths(string name)
    {
        DirectoryInfo runtime = new(RuntimeEnvironment.GetRuntimeDirectory());
        return runtime.Parent!.Parent!.EnumerateDirectories()
            .SelectMany(framework => framework.EnumerateDirectories($"{Environment.Version.ToString(2)}.*"))
            .Select(version => Path.Combine(version.FullName, name + ".dll"))
            .Where(File.Exists);
    }

    private IEnumerable<string> ReferencePaths(string name)
    {
        return compilations
            .SelectMany(compilation => compilation.References)
            .OfType<PortableExecutableReference>()
            .Select(portableExecutableReference => portableExecutableReference.FilePath)
            .OfType<string>()
            .Where(path => Path.GetFileNameWithoutExtension(path) == name);
    }
}
