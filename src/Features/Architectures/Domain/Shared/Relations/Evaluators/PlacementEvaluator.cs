using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal abstract record PlacementEvaluator: Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP022",
        "Wrong place",
        "{0} place '{1}'{2} must be {3}. Fix: change the contents of '{1}' to make it {3}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected Diagnostic Finding(PlaceContext context, object setting, string details = "")
    {
        return Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, details, setting);
    }
}
