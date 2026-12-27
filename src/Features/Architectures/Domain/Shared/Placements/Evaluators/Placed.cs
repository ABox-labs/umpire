using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

internal sealed record Placed(): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP015",
        "Unplaced type",
        "Type '{0}' is not in a place, and the default for unplaced types is Denied. Fix: move '{0}' to a place, add a place for its folder, or make the place around it Open.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        if(HasRule(context.Placement))
        {
            return [];
        }
        return context.UnplacedTypes.Select(namedTypeSymbol => Diagnostic.Create(diagnosticDescriptor, namedTypeSymbol.SourceLocation(), namedTypeSymbol.Name));
    }

    private bool HasRule(Placement placement)
    {
        return placement.Trait is Trait<PlaceContext> trait && (trait.Includes<Exclusive>() || trait.Includes<Open>());
    }
}
