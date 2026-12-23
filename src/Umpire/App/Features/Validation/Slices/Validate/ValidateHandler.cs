using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using ABox.Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.App.Features.Compilations.Slices.ReadSolution;
using ABox.Umpire.App.Features.Validation.Domain.Shared;
using ABox.Umpire.App.Plugins.Settings.Domain.Shared;
using ABox.Umpire.App.Plugins.Settings.Infrastructure;
using ABox.Umpire.Definition.Architectures;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler(IBus bus): Handler<ValidateCommand, Report>
{
    public override async Task<Result<Report>> HandleAsync(IEnvelope<ValidateCommand> envelope)
    {
        try
        {
            return await ValidateAsync(envelope.Message, envelope.Cancellation);
        }
        catch(SettingsException exception)
        {
            return new Error("value.not_valid", exception.Message);
        }
        catch(BuildException exception)
        {
            return new Error("build.failed", exception.Message);
        }
    }

    private async Task<Report> ValidateAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        UmpireConfig umpireConfig = new(Path.GetFullPath(command.Folder));
        string folder = umpireConfig.Root();
        string architectureName = ArchitectureName(umpireConfig);
        Result<Solution> solution = await bus.Publish(new ReadSolutionRequest(folder, umpireConfig.Get<BuildOptions>()), cancellationToken);
        Compilation[] compilations = await CompileAsync(solution.Value, cancellationToken);
        Result<Architecture> architecture = await bus.Publish(new LoadArchitectureRequest(compilations, architectureName), cancellationToken);
        ArchitectureOptions architectureOptions = architecture.Value.Options(umpireConfig.Get<ArchitectureOptions>());
        CheckResult checkResult = new ArchitectureCheck(architecture.Value, architectureOptions, folder).Check(solution.Value, compilations);
        return new Report(checkResult, umpireConfig.Get<ReportOptions>());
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
