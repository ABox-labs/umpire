using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record NamesEvaluator(ConnectionKind ConnectionKind, Type Type, Trait<PlaceContext>? Trait, int? Position): ConnectionEvaluator(ConnectionKind, Type, Trait, Position)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP020",
        "Wrong number of named types",
        "{0} type '{1}' has {2} {3} as a {5}, and {3} must be {4}. Fix: change the {5} of '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override DiagnosticDescriptor WrongNumber => diagnosticDescriptor;

    private protected override IEnumerable<TypeContext> Connected(TypeContext context)
    {
        return context.Get<TypeConnections>().From[context.NamedTypeSymbol]
            .Where(connection => connection.Kind == ConnectionKind && connection.IsAt(Position))
            .Select(connection => context.Other(connection.Type))
            .Where(argument => new OfConceptSelector(Type, null).Selects(argument, context))
            .Distinct();
    }
}
