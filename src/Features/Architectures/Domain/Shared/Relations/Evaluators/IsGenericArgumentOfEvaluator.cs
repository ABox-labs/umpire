using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Filters;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record IsGenericArgumentOfEvaluator(ConnectionKind ConnectionKind, Type Type, Count? Count, int? At): ConnectionEvaluator(ConnectionKind, Type, Count, At)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP018",
        "Wrong number of types that name it",
        "{0} type '{1}' is a {5} of {2} {3}, and {3} must be {4}. Fix: change the number of {3} that have '{1}' as a {5}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override DiagnosticDescriptor WrongNumber => diagnosticDescriptor;

    private protected override IEnumerable<TypeContext> Connected(TypeContext context)
    {
        return new GenericArgumentOf(ConnectionKind, Type, At).Owners(context).Where(owner => !owner.NamedTypeSymbol.IsAbstract);
    }
}
