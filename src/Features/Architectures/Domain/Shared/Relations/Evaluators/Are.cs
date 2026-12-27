using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record Are(IReadOnlyList<Trait<TypeContext>> Traits): TraitEvaluator<TypeContext>(Traits)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP010",
        "Type does not match",
        "{0} type '{1}' must be {2}. Fix: change '{1}' to be {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override Diagnostic Finding(TypeContext context, Trait<TypeContext> trait)
    {
        return Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, trait.Text);
    }
}
