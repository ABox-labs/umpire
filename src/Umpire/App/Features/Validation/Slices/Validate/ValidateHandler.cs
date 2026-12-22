using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadCompilations;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Plugins.Messages;
using Umpire.App.Plugins.Settings.Infrastructure;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler(ReadCompilationsHandler readCompilationsHandler, LoadArchitectureHandler loadArchitectureHandler)
    : CommandHandler<ValidateCommand, Report>
{
    public override async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        string folder = Path.GetDirectoryName(Path.GetFullPath(command.Path))!;
        UmpireConfig umpireConfig = new(folder);
        ReportOptions reportOptions = umpireConfig.Get<ReportOptions>();
        IReadOnlyList<ProjectCompilation> projectCompilations = await readCompilationsHandler.HandleAsync(new ReadCompilationsRequest(command.Path), cancellationToken);
        CSharpCompilation[] compilations = projectCompilations.Select(projectCompilation => projectCompilation.Compilation).ToArray();
        Architecture architecture = await loadArchitectureHandler.HandleAsync(new LoadArchitectureRequest(compilations), cancellationToken);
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
