namespace Umpire.App.Features.Compilations.Infrastructure;

internal sealed class ProjectList(DotnetCli dotnetCli)
{
    public async Task<IReadOnlyList<string>> ReadAsync(string path, CancellationToken cancellationToken)
    {
        if(path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
        {
            return [path];
        }
        string output = await dotnetCli.RunAsync(["sln", path, "list"], cancellationToken);
        string folder = Path.GetDirectoryName(Path.GetFullPath(path))!;
        return output.Split('\n', StringSplitOptions.TrimEntries)
            .Where(line => line.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
            .Select(line => Path.Combine(folder, line))
            .ToArray();
    }
}
