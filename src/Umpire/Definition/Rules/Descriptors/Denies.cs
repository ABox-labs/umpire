using Microsoft.CodeAnalysis;
using Umpire.App.Features.Compilations.Domain;
using Umpire.Definition.Placements;

namespace Umpire.Definition.Rules.Descriptors;

public sealed record Denies(Type Subject, Type Target): Descriptor(Subject)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP001",
        "Denied use",
        "{0} type '{1}' uses {2} type '{3}', and {0} denies {2}",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    internal override IEnumerable<Diagnostic> Check(ConceptMap conceptMap, TypeUses typeUses)
    {
        foreach(INamedTypeSymbol namedTypeSymbol in conceptMap.TypesOf(Subject))
        {
            foreach(IGrouping<INamedTypeSymbol, Location> uses in typeUses.Of(namedTypeSymbol).Where(uses => conceptMap.ConceptOf(uses.Key) == Target))
            {
                foreach(Location location in uses)
                {
                    yield return Diagnostic.Create(diagnosticDescriptor, location, Subject.Name, namedTypeSymbol.Name, Target.Name, uses.Key.Name);
                }
            }
        }
    }
}
