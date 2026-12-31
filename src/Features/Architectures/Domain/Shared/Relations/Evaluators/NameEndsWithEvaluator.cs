using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record NameEndsWithEvaluator(string Suffix): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP002",
        "Wrong name",
        "{0} type '{1}' has a name that does not end with '{2}'. Fix: rename '{1}' to end with '{2}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return context.Name.EndsWith(Suffix, StringComparison.Ordinal) ? [] : [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, Suffix)];
    }
}
