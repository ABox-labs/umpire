using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record NameStartsWithEvaluator(string Prefix): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP024",
        "Wrong name",
        "{0} type '{1}' has a name that does not start with '{2}'. Fix: rename '{1}' to start with '{2}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Name.StartsWith(Prefix, StringComparison.Ordinal) ? [context] : [];
    }

    protected override IEnumerable<Diagnostic> Report(TypeContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, Prefix)];
    }
}
