using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Descriptors;

public sealed record NameEndsWith(string Suffix): Descriptor<PlaceContext>(diagnosticDescriptor)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP002",
        "Wrong name",
        "{0} type '{1}' has a name that does not end with '{2}'. Fix: rename '{1}' to end with '{2}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override bool Fits(PlaceContext context)
    {
        return !Misnamed(context).Any();
    }

    public override IEnumerable<Diagnostic> Findings(PlaceContext context)
    {
        return Misnamed(context).Select(namedTypeSymbol => Diagnostic.Create(diagnosticDescriptor, namedTypeSymbol.Locations[0], context.ConceptName, namedTypeSymbol.Name, Suffix));
    }

    private IEnumerable<INamedTypeSymbol> Misnamed(PlaceContext context)
    {
        return context.Types.Where(namedTypeSymbol => !namedTypeSymbol.Name.EndsWith(Suffix, StringComparison.Ordinal));
    }
}
