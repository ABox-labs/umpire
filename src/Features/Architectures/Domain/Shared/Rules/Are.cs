using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public sealed record Are<TContext>(Trait<TContext> Trait): Evaluator<TContext> where TContext : IRuleContext
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP010",
        "Trait does not match",
        "{0} {1} must be {2}. Fix: change {3} to make it {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override string Phrase => $"Are {Trait}";

    protected override IEnumerable<Diagnostic> Check(TContext context)
    {
        return Trait.Parts(Operation.And)
            .Where(trait => !trait.Matches(context))
            .Select(trait => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Description, trait, context.FixTarget));
    }
}
