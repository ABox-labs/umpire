using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Placements;

internal sealed record MembersEvaluator(ResultTrait Result): Evaluator<PlaceContext>
{
    protected override ResultTrait? Expected => Result;

    protected override IEnumerable<IRuleContext> Matches(PlaceContext context)
    {
        return context.IsGroup ? context.Members() : context.Types.Select(context.TypeOf);
    }

    protected override IEnumerable<Diagnostic> Report(PlaceContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected)
    {
        return [context.MustBe(expected)];
    }
}
