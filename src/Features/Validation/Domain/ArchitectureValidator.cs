using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

internal sealed class ArchitectureValidator(Architecture architecture, ArchitectureOptions architectureOptions, string folder)
{
    public ValidationResult Validate(Solution solution)
    {
        string root = Path.Combine(folder, architectureOptions.Root ?? string.Empty);
        RuleBook ruleBook = architecture.RuleBook(architectureOptions);
        AppModel appModel = new(solution);
        ConceptMap conceptMap = appModel.Get(new ConceptMapQuery(architecture.Placement(ruleBook, architectureOptions), architectureOptions.PlacementStrategy, root));
        TypeContext[] typeContexts = conceptMap.PlacedTypes.Select(namedTypeSymbol => new TypeContext(namedTypeSymbol, conceptMap.Of(namedTypeSymbol)!, conceptMap, appModel)).ToArray();
        return new ValidationResult(Sort(ruleBook.Check(conceptMap.PlaceContexts).Concat(ruleBook.Check(typeContexts))), typeContexts.Length, conceptMap.UnplacedTypes.Count);
    }

    private Diagnostic[] Sort(IEnumerable<Diagnostic> diagnostics)
    {
        return diagnostics
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
    }
}
