using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Validation;

internal sealed class ArchitectureValidator(Architecture architecture, ArchitectureOptions architectureOptions, string folder)
{
    public ValidationResult Validate(Solution solution, IReadOnlyList<Compilation> compilations)
    {
        string root = Path.Combine(folder, architectureOptions.Root ?? string.Empty);
        RuleBook ruleBook = architecture.RuleBook(architectureOptions);
        ConceptMap conceptMap = new PlaceWalk(architectureOptions.PlacementStrategy, root, new AppModel(solution, compilations)).Map(architecture.Placement(ruleBook, architectureOptions));
        TypeContext[] typeContexts = conceptMap.PlacedTypes.Select(namedTypeSymbol => new TypeContext(namedTypeSymbol, conceptMap.Of(namedTypeSymbol)!, conceptMap)).ToArray();
        return new ValidationResult(Sort(ruleBook.Check(conceptMap.PlaceContexts).Concat(ruleBook.Check(typeContexts))), typeContexts.Length, conceptMap.TypesWithNoConcept);
    }

    private Diagnostic[] Sort(IEnumerable<Diagnostic> diagnostics)
    {
        return diagnostics
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
    }
}
