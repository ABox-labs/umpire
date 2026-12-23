using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;

namespace Umpire.App.Features.Validation.Domain.Shared;

internal sealed class ArchitectureCheck(Architecture architecture, ArchitectureOptions architectureOptions, string folder)
{
    public CheckResult Check(Solution solution, IReadOnlyList<Compilation> compilations)
    {
        ConceptMap conceptMap = new PlaceWalk(architectureOptions.PlacementStrategy, folder).Map(architecture.Placement(), solution, compilations);
        return new CheckResult(Sort(Places(conceptMap).Concat(Rules(conceptMap, compilations))), conceptMap.TypeContexts.Count, conceptMap.TypesWithNoConcept);
    }

    private IEnumerable<Diagnostic> Places(ConceptMap conceptMap)
    {
        return conceptMap.PlaceContexts.SelectMany(placeContext => placeContext.Placement.Check(placeContext));
    }

    private IEnumerable<Diagnostic> Rules(ConceptMap conceptMap, IReadOnlyList<Compilation> compilations)
    {
        return architecture.RuleBook().Check(conceptMap.TypeContexts, new TypeUses(compilations, conceptMap), architectureOptions.Relation);
    }

    private Diagnostic[] Sort(IEnumerable<Diagnostic> diagnostics)
    {
        return diagnostics
            .OrderBy(diagnostic => diagnostic.Location.GetLineSpan().Path, StringComparer.Ordinal)
            .ThenBy(diagnostic => diagnostic.Location.SourceSpan.Start)
            .ToArray();
    }
}
