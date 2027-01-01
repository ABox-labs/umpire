using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record HasGenericArgumentEvaluator(ConnectionKind ConnectionKind, Type Type, ResultTrait? Result, int? At): ConnectionEvaluator(ConnectionKind, Type, Result, At)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP020",
        "Wrong number of named types",
        "{0} type '{1}' has {2} {3} as a {5}, and {3} must be {4}. Fix: change the {5} of '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected override string Object => $"{Connected} as {Position}{InSame}";

    private protected override DiagnosticDescriptor NumberDescriptor => diagnosticDescriptor;

    protected override IEnumerable<IRuleContext> Matches(TypeContext context)
    {
        return context.Get<TypeConnections>().From[context.NamedTypeSymbol]
            .Where(connection => connection.Kind == ConnectionKind && connection.IsAt(At))
            .Select(connection => context.TypeOf(connection.Type))
            .Where(argument => new OfConceptSelector(Type, null).Selects(argument, context))
            .Distinct();
    }
}
