using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed record PlaceResultEvaluator(ResultTrait Result): ResultEvaluator<PlaceContext, IRuleContext>(Result)
{
    protected override IEnumerable<IRuleContext> Matches(PlaceContext context)
    {
        return context.IsGroup ? context.Members() : context.Types.Select(context.TypeOf);
    }

    protected override Diagnostic WrongResult(PlaceContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return context.MustBe(expected);
    }
}
