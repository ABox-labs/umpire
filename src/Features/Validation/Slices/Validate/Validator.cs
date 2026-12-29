using System.ComponentModel;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.LoadArchitecture;
using ABox.Umpire.Compilations;
using ABox.Umpire.Compilations.ReadSolution;
using ABox.Umpire.Plugins.Settings;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation.Validate;

public sealed class Validator
{
    private readonly SolutionReader solutionReader = new();

    [Description("Checks the app in the folder with the architecture of its .umpireconfig.")]
    public async Task<Report> Validate([Description("The folder of the app. Without it: the current folder.")] string folder = ".", CancellationToken cancellationToken = default)
    {
        try
        {
            return await ValidateAsync(new UmpireConfig(Path.GetFullPath(folder)), cancellationToken);
        }
        catch(SettingsException exception)
        {
            return new Report(exception);
        }
    }

    private async Task<Report> ValidateAsync(UmpireConfig umpireConfig, CancellationToken cancellationToken)
    {
        string folder = umpireConfig.Root();
        string architectureName = ArchitectureName(umpireConfig);
        Solution solution = await solutionReader.ReadAsync(folder, umpireConfig.Get<BuildOptions>(), cancellationToken);
        Compilation[] compilations = await CompileAsync(solution, cancellationToken);
        Architecture architecture = await new ArchitectureLoader(solution, compilations).LoadAsync(architectureName, cancellationToken);
        ArchitectureOptions architectureOptions = architecture.Options(umpireConfig.Get<ArchitectureOptions>());
        ValidationResult validationResult = new ArchitectureValidator(architecture, architectureOptions, folder).Validate(solution, compilations);
        return new Report(validationResult, umpireConfig.Get<ReportOptions>());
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
