using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

public sealed record Are(IReadOnlyList<Trait> Traits): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP010",
        "Type does not match",
        "{0} type '{1}' must be {2}. Fix: change '{1}' to be {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override IEnumerable<Diagnostic> Findings(TypeContext context)
    {
        return Traits
            .Where(trait => !trait.Matches(context.NamedTypeSymbol))
            .Select(trait => Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, trait.Name));
    }
}
