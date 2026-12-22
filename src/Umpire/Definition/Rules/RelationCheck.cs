using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;
using Umpire.Definition.Placements;
using Umpire.Definition.Rules.Descriptors;

namespace Umpire.Definition.Rules;

internal sealed class RelationCheck(ConceptMap conceptMap, TypeUses typeUses)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP004",
        "Use with no rule",
        "{0} type '{1}' uses {2} type '{3}', and no rule allows it. Fix: add a Uses rule for {0}, or remove the use.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public IEnumerable<Diagnostic> Check(IReadOnlyList<Uses> uses)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.Types())
        {
            Type concept = conceptMap.ConceptOf(namedTypeSymbol)!;
            foreach(IGrouping<INamedTypeSymbol, Location> used in typeUses.Of(namedTypeSymbol).Where(used => Denied(namedTypeSymbol, concept, used.Key, uses)))
            {
                foreach(Location location in used)
                {
                    yield return Diagnostic.Create(diagnosticDescriptor, location, concept.Name, namedTypeSymbol.Name, conceptMap.ConceptOf(used.Key)!.Name, used.Key.Name);
                }
            }
        }
    }

    private bool Denied(INamedTypeSymbol namedTypeSymbol, Type concept, INamedTypeSymbol used, IReadOnlyList<Uses> uses)
    {
        Type? usedConcept = conceptMap.ConceptOf(used);
        return usedConcept is not null && usedConcept != concept && !uses.Any(rule => rule.Allows(namedTypeSymbol, used, conceptMap));
    }
}
