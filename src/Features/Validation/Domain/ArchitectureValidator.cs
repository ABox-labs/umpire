using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Engine;
using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Validation;

internal sealed class ArchitectureValidator(Architecture architecture, ArchitectureOptions architectureOptions, string folder)
{
    public ValidationResult Validate(Solution solution)
    {
        string placesFolder = Path.Combine(folder, architectureOptions.Root ?? string.Empty);
        Definition definition = architecture.Define(architectureOptions);
        AppLayout appLayout = new(definition.Placement, architectureOptions.PlacementStrategy, placesFolder);
        using OwnedScope root = new ModelRoot(solution, appLayout, new AppFolder(folder), architecture.Assemblies()).Build(new MicrosoftBridge(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true }));
        using OwnedScope scope = root.CreateChild();
        AppModel appModel = scope.Services.GetRequiredService<AppModel>();
        ConceptMap conceptMap = appModel.Get<ConceptMap>();
        PlaceContext[] placeContexts = conceptMap.PlaceContents.Select(content => new PlaceContext(content, appModel)).ToArray();
        TypeContext[] typeContexts = conceptMap.TypesInRoot
            .Select(namedTypeSymbol => new TypeContext(namedTypeSymbol, conceptMap.PlaceOf(namedTypeSymbol), conceptMap, appModel))
            .ToArray();
        EngineContext engineContext = new(appModel, definition.RuleBook, architectureOptions, placeContexts, typeContexts);
        IEnumerable<FindingContext> engineFindings = scope.Services.GetServices<EngineRule>().SelectMany(rule => rule.Check(engineContext));
        IEnumerable<FindingContext> findings = definition.RuleBook.Check(placeContexts).Concat(definition.RuleBook.Check(typeContexts)).Concat(engineFindings);
        return new ValidationResult(Sort(findings.Select(scope.Services.GetRequiredService<FindingWriter>().Write)), typeContexts.Length, conceptMap.PlacedTypes.Count + conceptMap.UnplacedTypes.Count - typeContexts.Length);
    }

    private Diagnostic[] Sort(IEnumerable<Diagnostic> diagnostics)
    {
        return diagnostics
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
    }
}
