using ABox.Umpire.Architectures.Placements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Relations.Evaluators;

internal sealed record CountEvaluator: PlacementEvaluator
{
    protected override IEnumerable<Diagnostic> Check(PlaceContext context)
    {
        if(context.Placement.Count is not Count count || context.IsGroup != context.Placement.Group)
        {
            return [];
        }
        return count.Accepts(context.IsGroup ? context.Places.Count : context.Types.Count) ? [] : [Finding(context, count)];
    }
}
