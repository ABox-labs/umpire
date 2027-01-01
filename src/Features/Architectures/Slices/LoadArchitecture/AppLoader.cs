using ABox.Umpire.Compilations;
using ABox.Umpire.Compilations.ReadSolution;
using ABox.Umpire.Plugins.Settings;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.LoadArchitecture;

internal sealed class AppLoader
{
    private readonly SolutionReader solutionReader = new();

    public async Task<LoadedApp> LoadAsync(UmpireConfig umpireConfig, CancellationToken cancellationToken)
    {
        string folder = umpireConfig.Root();
        string architectureName = ArchitectureName(umpireConfig);
        Solution solution = await solutionReader.ReadAsync(folder, umpireConfig.Get<BuildOptions>(), cancellationToken);
        Compilation[] compilations = await CompileAsync(solution, cancellationToken);
        Architecture architecture = await new ArchitectureLoader(solution, compilations).LoadAsync(architectureName, cancellationToken);
        return new LoadedApp(solution, architecture, architecture.Options(umpireConfig.Get<ArchitectureOptions>()));
    }

    private string ArchitectureName(UmpireConfig umpireConfig)
    {
        return umpireConfig.Get<CoreOptions>().Architecture ?? throw new SettingsException("umpire.architecture is not set. Set it to the name of the architecture type.");
    }

    private async Task<Compilation[]> CompileAsync(Solution solution, CancellationToken cancellationToken)
    {
        Compilation?[] compilations = await Task.WhenAll(solution.Projects.Select(project => project.GetCompilationAsync(cancellationToken)));
        return compilations.OfType<Compilation>().ToArray();
    }
}
