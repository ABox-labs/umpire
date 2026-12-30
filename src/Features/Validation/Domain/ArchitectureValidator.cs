using ABox.Composition.Microsoft;
using ABox.Composition.Scopes;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Map;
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
        RuleBook ruleBook = architecture.RuleBook(architectureOptions);
        AppLayout appLayout = new(architecture.Placement(ruleBook, architectureOptions), architectureOptions.PlacementStrategy, placesFolder);
        using OwnedScope root = new ModelRoot(solution, appLayout, architecture.Assemblies()).Build(new MicrosoftBridge(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true }));
        using OwnedScope scope = root.CreateChild();
        IServiceProvider models = scope.Services;
        ConceptMap conceptMap = models.GetRequiredService<Model<ConceptMap>>().Value;
        TypeContext[] typeContexts = conceptMap.TypesInRoot
            .Select(namedTypeSymbol => new TypeContext(namedTypeSymbol, conceptMap.PlaceOf(namedTypeSymbol), conceptMap, models))
            .Where(typeContext => typeContext.Place.Concept is not null || ruleBook.Of<TypeRule>().Any(typeRule => typeRule.Covers(typeContext)))
            .ToArray();
        return new ValidationResult(Sort(ruleBook.Check(conceptMap.PlaceContexts).Concat(ruleBook.Check(typeContexts))), typeContexts.Length, conceptMap.PlacedTypes.Count + conceptMap.UnplacedTypes.Count - typeContexts.Length);
    }

    private Diagnostic[] Sort(IEnumerable<Diagnostic> diagnostics)
    {
        return diagnostics
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
    }
}
