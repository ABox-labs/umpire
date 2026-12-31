using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed record PlaceCountEvaluator(Count Count): CountedEvaluator<PlaceContext, string>(Count)
{
    protected override IEnumerable<string> Matches(PlaceContext context)
    {
        return context.IsGroup ? context.Places : context.Types.Select(type => type.Name);
    }

    protected override Diagnostic WrongNumber(PlaceContext context, int found, Count expected)
    {
        return context.MustBe(expected);
    }
}
