using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Placements.Counts;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract record CountedEvaluator<TContext, TMatch>(Count? Count): Evaluator<TContext> where TContext : IRuleContext
{
    private protected virtual Count? Expected => Count ?? new Required();

    protected sealed override IEnumerable<Diagnostic> Check(TContext context)
    {
        if(Expected is not Count expected)
        {
            return [];
        }
        TMatch[] matches = Matches(context).ToArray();
        return expected.Accepts(matches.Length)
            ? Findings(context, matches)
            : Findings(context, matches).Append(WrongNumber(context, matches.Length, expected));
    }

    protected abstract IEnumerable<TMatch> Matches(TContext context);

    protected abstract Diagnostic WrongNumber(TContext context, int found, Count expected);

    private protected virtual IEnumerable<Diagnostic> Findings(TContext context, IReadOnlyList<TMatch> matches)
    {
        return [];
    }
}
