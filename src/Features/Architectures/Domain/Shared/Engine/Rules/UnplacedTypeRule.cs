using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class UnplacedTypeRule: EngineRule
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP015",
        "Unplaced type",
        "No statement names type '{0}', and the place '{1}' is {2}. Fix: move '{0}' to a different place, or add a place or a Has rule for it.",
        "Placement",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        (PlaceRule Rule, HasEvaluator Evaluator)[] stated = context.Rules.Stated<PlaceRule, HasEvaluator>().ToArray();
        return context.Places
            .Where(place => place.Placement.Concept is not IConceptResolver)
            .SelectMany(place => Refused(place, stated).Select(type => Diagnostic.Create(diagnosticDescriptor, type.Location, type.Name, place.Name, place.Placement.Trait)));
    }

    private static IEnumerable<TypeContext> Refused(PlaceContext place, (PlaceRule Rule, HasEvaluator Evaluator)[] stated)
    {
        TypeContext[] refused = place.Types.Concat(place.UnplacedTypes)
            .Select(place.TypeOf)
            .Where(type => !place.Placement.Trait.Permits(place, type))
            .ToArray();
        return refused.Where(type => !place.Contains(type.NamedTypeSymbol) || !IsNamed(place, type, stated));
    }

    private static bool IsNamed(PlaceContext place, TypeContext type, (PlaceRule Rule, HasEvaluator Evaluator)[] stated)
    {
        return place.Placement.Names(type.NamedTypeSymbol) || stated.Any(has => has.Rule.Selects(place.Place) && has.Evaluator.Selects(type));
    }
}
