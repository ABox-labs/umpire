using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record Required(): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP006",
        "Required place is empty",
        "{0} place '{1}' has no {0}, and {0} is Required. Fix: add a {0} to '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override IEnumerable<Diagnostic> Findings(PlaceContext context)
    {
        if(context.Count > 0)
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name)];
    }
}
