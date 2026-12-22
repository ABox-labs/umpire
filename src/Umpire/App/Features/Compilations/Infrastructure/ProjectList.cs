namespace Umpire.App.Features.Compilations.Infrastructure;

internal sealed class ProjectList
{
    private readonly string[] outputFolders = ["bin", "obj"];

    public IReadOnlyList<string> Read(string folder)
    {
        return Directory.EnumerateFiles(folder, "*.csproj", SearchOption.AllDirectories)
            .Where(project => !Path.GetRelativePath(folder, project).Split(Path.DirectorySeparatorChar).Any(outputFolders.Contains))
            .Order(StringComparer.Ordinal)
            .ToArray();
    }
}
