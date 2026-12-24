using ABox.Umpire.App.Features.Compilations.Domain.Shared;
using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.App.Features.Validation.Domain.Shared;

internal sealed class ArchitectureCheck(Architecture architecture, ArchitectureOptions architectureOptions, string folder)
{
    public CheckResult Check(Solution solution, IReadOnlyList<Compilation> compilations)
    {
        string root = Path.Combine(folder, architectureOptions.Root ?? string.Empty);
        ConceptMap conceptMap = new PlaceWalk(architectureOptions.PlacementStrategy, root).Map(architecture.Placement(), solution, compilations);
        return new CheckResult(Sort(Places(conceptMap).Concat(Rules(conceptMap, compilations))), conceptMap.TypeContexts.Count, conceptMap.TypesWithNoConcept);
    }

    private IEnumerable<Diagnostic> Places(ConceptMap conceptMap)
    {
        return conceptMap.PlaceContexts.SelectMany(placeContext => placeContext.Placement.Check(placeContext)).Concat(new UnplacedTypes(conceptMap, architectureOptions).Check());
    }

    private IEnumerable<Diagnostic> Rules(ConceptMap conceptMap, IReadOnlyList<Compilation> compilations)
    {
        return architecture.RuleBook().Check(conceptMap.TypeContexts, new TypeUses(compilations, conceptMap), architectureOptions);
    }

    private Diagnostic[] Sort(IEnumerable<Diagnostic> diagnostics)
    {
        return diagnostics
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
    }
}
