using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record AtMost(int Maximum): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP008",
        "Place has too many",
        "{0} place '{1}' has {2} {0}, and {0} is AtMost({3}). Fix: keep at most {3} {0} in '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override IEnumerable<Diagnostic> Findings(PlaceContext context)
    {
        if(context.Count <= Maximum)
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, context.Count, Maximum)];
    }
}
