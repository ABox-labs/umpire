using ABox.Umpire.Architectures.Connections;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Relations;

public abstract record ConnectionEvaluator(ConnectionKind ConnectionKind, Type Type, ResultTrait? Result, int? At): Evaluator<TypeContext>
{
    public Type? Same
    {
        get; init;
    }

    internal override object Topic => this with { Result = null, Same = null };

    internal override string Ending => Same is null ? string.Empty : $".InSame<{Same.Title()}>()";

    protected override ResultTrait? Expected => Result ?? base.Expected;

    private protected override string Limits => Same is null ? string.Empty : $" in the same {Same.Name}";

    private protected override IEnumerable<Finding> CheckMatches(TypeContext context, IReadOnlyList<IRuleContext> matches)
    {
        return matches.OfType<TypeContext>()
            .Where(other => !IsInSame(context, other))
            .Select(other => new Finding(context, context.Location, [other]));
    }

    private bool IsInSame(TypeContext context, TypeContext other)
    {
        return Same is null || (context.PlaceOf(Same) is Place place && other.PlaceOf(Same)?.Name == place.Name);
    }
}
