using ABox.Umpire.Definition.Architectures;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Placements;

internal sealed class UnplacedTypes(ConceptMap conceptMap, ArchitectureOptions architectureOptions)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP015",
        "Unplaced type",
        "Type '{0}' is not in a place, and the default for unplaced types is Denied. Fix: move '{0}' to a place, add a place for its folder, or make the place around it Open.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public IEnumerable<Diagnostic> Check()
    {
        return architectureOptions.DefaultUnplacedType == Verdict.Denied ? WithNoRule().Select(Finding) : [];
    }

    private IEnumerable<INamedTypeSymbol> WithNoRule()
    {
        return conceptMap.PlaceContexts
            .Where(placeContext => !placeContext.Placement.HasRuleForUnplacedTypes)
            .SelectMany(placeContext => placeContext.Strangers)
            .Select(typeContext => typeContext.NamedTypeSymbol)
            .Concat(conceptMap.TypesWithNoConcept);
    }

    private Diagnostic Finding(INamedTypeSymbol namedTypeSymbol)
    {
        return Diagnostic.Create(diagnosticDescriptor, namedTypeSymbol.Locations[0], namedTypeSymbol.Name);
    }
}
