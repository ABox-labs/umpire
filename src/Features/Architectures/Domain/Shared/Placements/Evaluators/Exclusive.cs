using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record Exclusive(): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP009",
        "Exclusive place has other types",
        "{0} place '{1}' has types outside its places: {2}, and {0} is Exclusive. Fix: move them to a place of '{1}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override IEnumerable<Diagnostic> Findings(PlaceContext context)
    {
        if(context.Strangers.Count == 0)
        {
            return [];
        }
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, string.Join(", ", context.Strangers.Select(stranger => stranger.Name)))];
    }
}
