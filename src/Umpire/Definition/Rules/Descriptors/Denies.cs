using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain.Shared;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record Denies(Selector Subject, Target Target): RelationDescriptor(Subject, Target)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP001",
        "Denied use",
        "{0} type '{1}' uses {2} type '{3}', and {4} denies {5}. Fix: remove the use of '{3}' from '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.Types().Where(namedTypeSymbol => Subject.Contains(namedTypeSymbol, conceptMap)))
        {
            foreach(IGrouping<INamedTypeSymbol, Location> uses in typeUses.Of(namedTypeSymbol).Where(uses => Target.Matches(namedTypeSymbol, uses.Key, conceptMap)))
            {
                foreach(Location location in uses)
                {
                    yield return Diagnostic.Create(diagnosticDescriptor, location, conceptMap.ConceptOf(namedTypeSymbol)!.Name, namedTypeSymbol.Name, conceptMap.ConceptOf(uses.Key)!.Name, uses.Key.Name, Subject.Text, Target.Text);
                }
            }
        }
    }
}
