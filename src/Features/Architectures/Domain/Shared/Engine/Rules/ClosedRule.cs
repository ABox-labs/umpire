using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Evaluators;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Engine.Rules;

internal sealed class ClosedRule: PlaceSettingRule
{
    public override IEnumerable<Diagnostic> Check(EngineContext context)
    {
        (PlaceRule Rule, HasEvaluator Evaluator)[] stated = context.Rules.Stated<PlaceRule, HasEvaluator>().ToArray();
        return context.Places
            .Where(place => place.Placement.Contents == Contents.Closed)
            .Select(place => (Place: place, Undefined: Undefined(place, stated.Where(has => has.Rule.Selects(place.Place)).Select(has => has.Evaluator).ToArray())))
            .Where(found => found.Undefined.Length > 0)
            .Select(found => Finding(found.Place, Contents.Closed, $" with unplaced types {string.Join(", ", found.Undefined)}"));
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
