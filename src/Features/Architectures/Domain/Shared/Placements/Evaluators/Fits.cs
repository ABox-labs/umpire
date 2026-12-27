using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record Fits(IReadOnlyList<Trait<PlaceContext>> Traits): TraitEvaluator<PlaceContext>(Traits)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP006",
        "Place does not match",
        "{0} place '{1}' must be {2}, and it has {3}. Fix: change '{1}' to be {2}.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override Diagnostic Finding(PlaceContext context, Trait<PlaceContext> trait)
    {
        return Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, trait.Text, Content(context));
    }

    private string Content(PlaceContext context)
    {
        string content = $"{context.Count} {context.ConceptName}";
        if(context.Strangers.Count == 0)
        {
            return content;
        }
        return $"{content} and types outside its places: {string.Join(", ", context.Strangers.Select(stranger => stranger.Name))}";
    }
}
