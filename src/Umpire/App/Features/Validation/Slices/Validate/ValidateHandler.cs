using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadSolution;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Plugins.Messages;
using Umpire.App.Plugins.Settings.Domain.Shared;
using Umpire.App.Plugins.Settings.Infrastructure;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler(ReadSolutionHandler readSolutionHandler, LoadArchitectureHandler loadArchitectureHandler)
    : CommandHandler<ValidateCommand, Report>
{
    public override async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        UmpireConfig umpireConfig = new(Path.GetFullPath(command.Folder));
        string folder = umpireConfig.Root();
        ReportOptions reportOptions = umpireConfig.Get<ReportOptions>();
        string architectureName = umpireConfig.Get<RunOptions>().Architecture ?? throw new SettingsException("umpire.architecture is not set. Set it to the name of the architecture type.");
        Solution solution = await readSolutionHandler.HandleAsync(new ReadSolutionRequest(folder, umpireConfig.Get<BuildOptions>()), cancellationToken);
        Compilation?[] projectCompilations = await Task.WhenAll(solution.Projects.Select(project => project.GetCompilationAsync(cancellationToken)));
        Compilation[] compilations = projectCompilations.OfType<Compilation>().ToArray();
        Architecture architecture = await loadArchitectureHandler.HandleAsync(new LoadArchitectureRequest(compilations, architectureName), cancellationToken);
        ArchitectureOptions architectureOptions = architecture.Options();
        ConceptMap conceptMap = new PlaceWalk(architectureOptions.PlacementStrategy, folder).Map(architecture.Placement(), solution, compilations);
        TypeUses typeUses = new(compilations, conceptMap);
        Diagnostic[] diagnostics = conceptMap.PlaceContexts.SelectMany(placeContext => placeContext.Placement.Check(placeContext))
            .Concat(architecture.RuleBook().Check(conceptMap.TypeContexts, typeUses, architectureOptions.Relation))
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
        return new Report(diagnostics, reportOptions);
    }
}
