using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadSolution;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Plugins.Messages;
using Umpire.App.Plugins.Settings.Domain.Shared;
using Umpire.App.Plugins.Settings.Infrastructure;
using Umpire.Definition.Architectures;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler(ReadSolutionHandler readSolutionHandler, LoadArchitectureHandler loadArchitectureHandler)
    : CommandHandler<ValidateCommand, Report>
{
    public override async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        UmpireConfig umpireConfig = new(Path.GetFullPath(command.Folder));
        string folder = umpireConfig.Root();
        string architectureName = ArchitectureName(umpireConfig);
        Solution solution = await readSolutionHandler.HandleAsync(new ReadSolutionRequest(folder, umpireConfig.Get<BuildOptions>()), cancellationToken);
        Compilation[] compilations = await CompileAsync(solution, cancellationToken);
        Architecture architecture = await loadArchitectureHandler.HandleAsync(new LoadArchitectureRequest(compilations, architectureName), cancellationToken);
        ArchitectureOptions architectureOptions = architecture.Options(umpireConfig.Get<ArchitectureOptions>());
        IReadOnlyList<Diagnostic> diagnostics = new ArchitectureCheck(architecture, architectureOptions, folder).Check(solution, compilations);
        return new Report(diagnostics, umpireConfig.Get<ReportOptions>());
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
