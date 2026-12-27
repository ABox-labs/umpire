using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public sealed record Are<TContext>(IReadOnlyList<Trait<TContext>> Traits): Evaluator<TContext> where TContext : IRuleContext
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP010",
        "Trait does not match",
        "{0} {1} must be {2}. Fix: change '{3}' to be {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override IEnumerable<Diagnostic> Findings(TContext context)
    {
        return Traits
            .Where(trait => !trait.Matches(context))
            .Select(trait => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Description, trait, context.Name));
    }
}
