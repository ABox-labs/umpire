using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules;

internal sealed class RelationCheck(ConceptMap conceptMap, TypeUses typeUses)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP004",
        "Use with no rule",
        "{0} type '{1}' uses {2} type '{3}', and no rule covers it, and the relation default is Denied. Fix: add a Uses rule for {0}, or remove the use.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public IEnumerable<Diagnostic> Check(IReadOnlyList<RelationDescriptor> relationDescriptors)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.Types())
        {
            Type concept = conceptMap.ConceptOf(namedTypeSymbol)!;
            foreach(IGrouping<INamedTypeSymbol, Location> used in typeUses.Of(namedTypeSymbol).Where(used => Uncovered(namedTypeSymbol, concept, used.Key, relationDescriptors)))
            {
                foreach(Location location in used)
                {
                    yield return Diagnostic.Create(diagnosticDescriptor, location, concept.Name, namedTypeSymbol.Name, conceptMap.ConceptOf(used.Key)!.Name, used.Key.Name);
                }
            }
        }
    }

    private bool Uncovered(INamedTypeSymbol namedTypeSymbol, Type concept, INamedTypeSymbol used, IReadOnlyList<RelationDescriptor> relationDescriptors)
    {
        Type? usedConcept = conceptMap.ConceptOf(used);
        return usedConcept is not null && usedConcept != concept && !relationDescriptors.Any(relationDescriptor => relationDescriptor.Covers(namedTypeSymbol, used, conceptMap));
    }
}
