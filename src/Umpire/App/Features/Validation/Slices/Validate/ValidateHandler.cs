using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadCompilations;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Plugins.Messages;
using Umpire.App.Plugins.Settings.Domain.Shared;
using Umpire.App.Plugins.Settings.Infrastructure;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler(ReadCompilationsHandler readCompilationsHandler, LoadArchitectureHandler loadArchitectureHandler)
    : CommandHandler<ValidateCommand, Report>
{
    public override async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        UmpireConfig umpireConfig = new(Path.GetFullPath(command.Folder));
        string folder = umpireConfig.Root();
        ReportOptions reportOptions = umpireConfig.Get<ReportOptions>();
        string architectureName = umpireConfig.Get<RunOptions>().Architecture ?? throw new SettingsException("umpire.architecture is not set. Set it to the name of the architecture type.");
        IReadOnlyList<ProjectCompilation> projectCompilations = await readCompilationsHandler.HandleAsync(new ReadCompilationsRequest(folder, umpireConfig.Get<BuildOptions>()), cancellationToken);
        CSharpCompilation[] compilations = projectCompilations.Select(projectCompilation => projectCompilation.Compilation).ToArray();
        Architecture architecture = await loadArchitectureHandler.HandleAsync(new LoadArchitectureRequest(compilations, architectureName), cancellationToken);
        ArchitectureOptions architectureOptions = architecture.Options();
        ConceptMap conceptMap = new PlaceWalk(architectureOptions.PlacementStrategy).Map(architecture.Placement(), projectCompilations, folder);
        TypeUses typeUses = new(compilations);
        Diagnostic[] diagnostics = new PlacementCheck(conceptMap).Check()
            .Concat(architecture.RuleBook().Check(conceptMap, typeUses, architectureOptions.Relation))
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
        return new Report(diagnostics, reportOptions);
    }
}
