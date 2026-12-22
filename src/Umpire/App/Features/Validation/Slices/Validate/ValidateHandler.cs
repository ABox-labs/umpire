using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadCompilations;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Infrastructure;
using Umpire.App.Plugins.Messages;
using Umpire.App.Plugins.Settings.Infrastructure;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler(ReadCompilationsHandler readCompilationsHandler, LoadArchitectureHandler loadArchitectureHandler)
    : CommandHandler<ValidateCommand, Report>
{
    private readonly SarifWriter sarifWriter = new();

    public override async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        string folder = Path.GetDirectoryName(Path.GetFullPath(command.Path))!;
        UmpireConfig umpireConfig = new(folder);
        ReportOptions reportOptions = umpireConfig.Get<ReportOptions>();
        IReadOnlyList<ProjectCompilation> projectCompilations = await readCompilationsHandler.HandleAsync(new ReadCompilationsRequest(command.Path), cancellationToken);
        CSharpCompilation[] compilations = projectCompilations.Select(projectCompilation => projectCompilation.Compilation).ToArray();
        Architecture architecture = await loadArchitectureHandler.HandleAsync(new LoadArchitectureRequest(compilations), cancellationToken);
        Placement placement = architecture.Placement();
        ConceptMap conceptMap = new PlaceWalk(architecture.Options().PlacementStrategy).Map(placement, projectCompilations, folder);
        TypeUses typeUses = new(compilations);
        Diagnostic[] diagnostics = architecture.RuleBook(placement).Descriptors
            .SelectMany(descriptor => descriptor.Check(conceptMap, typeUses))
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
        Report report = new(diagnostics, reportOptions);
        if(reportOptions.Sarif is not null)
        {
            using FileStream fileStream = File.Create(Path.Combine(folder, reportOptions.Sarif));
            sarifWriter.Write(report, fileStream);
        }
        return report;
    }
}
