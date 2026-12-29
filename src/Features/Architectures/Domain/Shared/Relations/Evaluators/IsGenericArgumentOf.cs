using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Traits;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record IsGenericArgumentOf(Type Type, Trait<PlaceContext>? Trait, int? Position): GenericEvaluator(Type, Trait, Position)
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP018",
        "Wrong number of generic types",
        "{0} type '{1}' is a generic argument of {2} {3}, and {3} must be {4}. Fix: change the number of {3} that have '{1}' as a generic argument.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private protected override DiagnosticDescriptor WrongNumber => diagnosticDescriptor;

    private protected override IEnumerable<TypeContext> Connected(TypeContext context)
    {
        return new GenericArgumentOf(Type, Position).Owners(context).Where(owner => !owner.NamedTypeSymbol.IsAbstract);
    }
}
