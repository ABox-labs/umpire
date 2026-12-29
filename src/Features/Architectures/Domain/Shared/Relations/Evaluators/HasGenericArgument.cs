using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record HasGenericArgument(Type Type, Trait<PlaceContext>? Trait, int? Position): GenericEvaluator(Type, Trait, Position)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP020",
        "Wrong number of generic arguments",
        "{0} type '{1}' has {2} {3} as a generic argument, and {3} must be {4}. Fix: change the generic arguments in the base type or interfaces of '{1}'.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override DiagnosticDescriptor WrongNumber => diagnosticDescriptor;

    private protected override IEnumerable<TypeContext> Connected(TypeContext context)
    {
        return context.ConceptMap.GenericArguments.Of(context.NamedTypeSymbol)
            .Where(genericArgument => genericArgument.IsAt(Position))
            .Select(genericArgument => context.Other(genericArgument.Type))
            .Where(argument => new OfConcept(Type, null).Selects(argument, context))
            .Distinct();
    }
}
