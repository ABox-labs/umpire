using ABox.Umpire.Architectures.Rules.Conditions;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

internal sealed class Requirement<TContext>(Condition<TContext> condition) where TContext : IRuleContext
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP003",
        "Combination does not fit",
        "{0} '{1}' does not fit {2}. Fix: change '{1}' to fit {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public IEnumerable<Diagnostic> Check(TContext context)
    {
        return condition.Parts().SelectMany(part => part is Descriptor<TContext> descriptor ? descriptor.Findings(context) : Findings(part, context));
    }

    private IEnumerable<Diagnostic> Findings(Condition<TContext> part, TContext context)
    {
        return part.Fits(context) ? [] : [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, part.Text)];
    }
}
