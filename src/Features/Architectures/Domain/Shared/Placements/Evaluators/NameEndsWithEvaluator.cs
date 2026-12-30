using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements.Evaluators;

public sealed record NameEndsWithEvaluator(string Suffix): Evaluator<PlaceContext>
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP002",
        "Wrong name",
        "{0} type '{1}' has a name that does not end with '{2}'. Fix: rename '{1}' to end with '{2}'.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        return Misnamed(context).Select(namedTypeSymbol => Diagnostic.Create(diagnosticDescriptor, namedTypeSymbol.SourceLocation(), context.ConceptName, namedTypeSymbol.Name, Suffix));
    }

    private IEnumerable<INamedTypeSymbol> Misnamed(PlaceContext context)
    {
        return context.Types.Where(namedTypeSymbol => !namedTypeSymbol.Name.EndsWith(Suffix, StringComparison.Ordinal));
    }
}
