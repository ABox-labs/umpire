using ABox.Messages.Bus;
using ABox.Messages.Envelopes;
using ABox.Messages.Envelopes.Results;
using ABox.Messages.Handlers;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.LoadArchitecture;
using ABox.Umpire.Compilations;
using ABox.Umpire.Compilations.ReadSolution;
using ABox.Umpire.Plugins.Settings;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation.Validate;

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
        Result<Solution> solution = await bus.Send(new ReadSolutionRequest(folder, umpireConfig.Get<BuildOptions>()), cancellationToken);
        Compilation[] compilations = await CompileAsync(solution.Value, cancellationToken);
        Result<Architecture> architecture = await bus.Send(new LoadArchitectureRequest(compilations, architectureName), cancellationToken);
        ArchitectureOptions architectureOptions = architecture.Value.Options(umpireConfig.Get<ArchitectureOptions>());
        ValidationResult validationResult = new ArchitectureValidator(architecture.Value, architectureOptions, folder).Validate(solution.Value, compilations);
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
