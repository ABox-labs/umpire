using Microsoft.CodeAnalysis;
using Umpire.App.Features.Architectures.Slices.LoadArchitecture;
using Umpire.App.Features.Compilations.Domain;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.App.Features.Compilations.Slices.ReadCompilation;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Plugins.Messages;
using Umpire.App.Plugins.Settings.Infrastructure;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed class ValidateHandler(ReadCompilationHandler readCompilationHandler, LoadArchitectureHandler loadArchitectureHandler)
    : CommandHandler<ValidateCommand, Report>
{
    private readonly PathStrategy pathStrategy = new();

    public override async Task<Report> HandleAsync(ValidateCommand command, CancellationToken cancellationToken)
    {
        UmpireConfig umpireConfig = new(Path.GetDirectoryName(Path.GetFullPath(command.Project))!);
        ReportOptions reportOptions = umpireConfig.Get<ReportOptions>();
        ProjectCompilation projectCompilation = await readCompilationHandler.HandleAsync(new ReadCompilationRequest(command.Project), cancellationToken);
        Architecture architecture = await loadArchitectureHandler.HandleAsync(new LoadArchitectureRequest(projectCompilation.Compilation), cancellationToken);
        Placement placement = architecture.Placement();
        ConceptMap conceptMap = pathStrategy.Map(placement, projectCompilation);
        TypeUses typeUses = new(projectCompilation.Compilation);
        Diagnostic[] diagnostics = architecture.RuleBook(placement).Descriptors
            .SelectMany(descriptor => descriptor.Check(conceptMap, typeUses))
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
        return new Report(diagnostics, reportOptions);
    }
}
