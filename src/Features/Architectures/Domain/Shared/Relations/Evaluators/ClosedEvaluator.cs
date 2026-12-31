using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record ClosedEvaluator(IReadOnlyList<PlaceRule> PlaceRules): PlacementEvaluator
{
    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        if(context.Placement.Contents != Contents.Closed)
        {
            return [];
        }
        string[] undefined = context.Types.Where(type => !IsDefined(context, type)).Concat(context.UnplacedTypes).Select(type => type.Name).Order(StringComparer.Ordinal).ToArray();
        return undefined.Length == 0 ? [] : [Finding(context, Contents.Closed, $" with unplaced types {string.Join(", ", undefined)}")];
    }

    private bool IsDefined(PlaceContext context, INamedTypeSymbol namedTypeSymbol)
    {
        return context.Placement.Names(namedTypeSymbol) || Contained(context).Any(has => has.Selects(context.TypeOf(namedTypeSymbol)));
    }

    private IEnumerable<HasEvaluator> Contained(PlaceContext context)
    {
        return PlaceRules
            .Where(placeRule => placeRule.Selects(context.Place))
            .SelectMany(placeRule => placeRule.Evaluator?.Required() ?? [])
            .OfType<HasEvaluator>();
    }
}
