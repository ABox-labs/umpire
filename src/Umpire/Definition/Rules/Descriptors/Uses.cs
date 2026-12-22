using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record Uses(Selector Subject, Target Target): Descriptor
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP004",
        "Unlisted use",
        "{0} type '{1}' uses {2} type '{3}', and {4} uses only {5}",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.Types().Where(namedTypeSymbol => Subject.Contains(namedTypeSymbol, conceptMap)))
        {
            Type concept = conceptMap.ConceptOf(namedTypeSymbol)!;
            foreach(IGrouping<INamedTypeSymbol, Location> uses in typeUses.Of(namedTypeSymbol).Where(uses => Unlisted(namedTypeSymbol, concept, uses.Key, conceptMap)))
            {
                foreach(Location location in uses)
                {
                    yield return Diagnostic.Create(diagnosticDescriptor, location, concept.Name, namedTypeSymbol.Name, conceptMap.ConceptOf(uses.Key)!.Name, uses.Key.Name, Subject.Text, Target.Text);
                }
            }
        }
    }

    private bool Unlisted(INamedTypeSymbol namedTypeSymbol, Type concept, INamedTypeSymbol used, ConceptMap conceptMap)
    {
        Type? usedConcept = conceptMap.ConceptOf(used);
        return usedConcept is not null && usedConcept != concept && !Target.Matches(namedTypeSymbol, used, conceptMap);
    }
}
