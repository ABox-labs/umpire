using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Filters;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record IsGenericArgumentOfEvaluator(ConnectionKind ConnectionKind, Type Type, ResultTrait? Result, int? At): ConnectionEvaluator(ConnectionKind, Type, Result, At)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP018",
        "Wrong number of types that name it",
        "{0} type '{1}' is a {5} of {2} {3}, and {3} must be {4}. Fix: change the number of {3} that have '{1}' as a {5}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override string Object => $"{Position} of {Connected}{InSame}";

    private protected override DiagnosticDescriptor NumberDescriptor => diagnosticDescriptor;

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return new GenericArgumentOf(ConnectionKind, Type, null, At).Owners(context).Where(owner => !owner.NamedTypeSymbol.IsAbstract);
    }
}
