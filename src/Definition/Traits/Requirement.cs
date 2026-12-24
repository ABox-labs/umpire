using ABox.Umpire.Definition.Conditions;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Definition.Traits;

internal sealed class Requirement<T>(Condition<T> condition) where T : ITraitContext
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP003",
        "Combination does not fit",
        "{0} '{1}' does not fit {2}. Fix: change '{1}' to fit {2}.",
        "Traits",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public IEnumerable<Diagnostic> Check(T context)
    {
        return condition.Parts().Where(part => !part.Fits(context)).Select(misfit => Finding(misfit, context));
    }

    private Diagnostic Finding(Condition<T> misfit, T context)
    {
        return misfit is Trait<T> trait
            ? Diagnostic.Create(trait.DiagnosticDescriptor, context.Location, [context.ConceptName, context.Name, .. trait.Details(context)])
            : Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, misfit.Text);
    }
}
