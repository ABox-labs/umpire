using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Traits;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class ClosedRule: EngineRule
{
    public override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        (PlaceRule Rule, HasEvaluator Evaluator)[] stated = context.Rules.Stated<PlaceRule, HasEvaluator>().ToArray();
        return context.Places
            .Where(place => place.Placement.Get<Contents>() is Closed)
            .Select(place => (Place: place, Undefined: Undefined(place, stated.Where(has => has.Rule.Selects(place.Place)).Select(has => has.Evaluator).ToArray())))
            .Where(found => found.Undefined.Length > 0)
            .Select(found => found.Place.MustBe(new Closed(), $" with unplaced types {string.Join(", ", found.Undefined)}"));
    }

    private static string[] Undefined(PlaceContext place, HasEvaluator[] stated)
    {
        return place.Types
            .Where(type => !place.Placement.Names(type) && !stated.Any(has => has.Selects(place.TypeOf(type))))
            .Concat(place.UnplacedTypes)
            .Select(type => type.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();
    }
}
