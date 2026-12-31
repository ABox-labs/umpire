using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Engine;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Umpire.Validation;

internal sealed class ArchitectureValidator(Architecture architecture, ArchitectureOptions architectureOptions, string folder)
{
    public ValidationResult Validate(Solution solution)
    {
        string placesFolder = Path.Combine(folder, architectureOptions.Root ?? string.Empty);
        RuleBook written = architecture.Written();
        Placement placement = architecture.Placement(written, architectureOptions);
        RuleBook ruleBook = architecture.RuleBook(written, placement);
        AppLayout appLayout = new(placement, architectureOptions.PlacementStrategy, placesFolder);
        using OwnedScope root = new ModelRoot(solution, appLayout, architecture.Assemblies()).Build(new MicrosoftBridge(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true }));
        using OwnedScope scope = root.CreateChild();
        AppModel appModel = scope.Services.GetRequiredService<AppModel>();
        ConceptMap conceptMap = appModel.Get<ConceptMap>();
        PlaceContext[] placeContexts = conceptMap.PlaceContents.Select(content => new PlaceContext(content, appModel)).ToArray();
        TypeContext[] typeContexts = conceptMap.TypesInRoot
            .Select(namedTypeSymbol => new TypeContext(namedTypeSymbol, conceptMap.PlaceOf(namedTypeSymbol), conceptMap, appModel))
            .ToArray();
        EngineContext engineContext = new(appModel, ruleBook, architectureOptions, placeContexts, typeContexts);
        IEnumerable<Diagnostic> engineFindings = scope.Services.GetServices<EngineRule>().Where(rule => rule.Runs(architectureOptions)).SelectMany(rule => rule.Check(engineContext));
        return new ValidationResult(Sort(ruleBook.Check(placeContexts).Concat(ruleBook.Check(typeContexts)).Concat(engineFindings)), typeContexts.Length, conceptMap.PlacedTypes.Count + conceptMap.UnplacedTypes.Count - typeContexts.Length);
    }

    private Diagnostic[] Sort(IEnumerable<Diagnostic> diagnostics)
    {
        return diagnostics
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
    }
}
