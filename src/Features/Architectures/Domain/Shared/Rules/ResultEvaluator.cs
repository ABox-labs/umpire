using ABox.Umpire.Architectures.Rules.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract record ResultEvaluator<TContext, TMatch>(ResultTrait? Result): Evaluator<TContext> where TContext : IRuleContext where TMatch : class, IRuleContext
{
    private protected virtual ResultTrait? Expected => Result ?? new Required();

    protected sealed override IEnumerable<Diagnostic> Check(TContext context)
    {
        if(Expected is not ResultTrait expected)
        {
            return [];
        }
        TMatch[] matches = Matches(context).ToArray();
        return expected.Check(matches)
            ? Findings(context, matches)
            : Findings(context, matches).Append(WrongResult(context, matches, expected));
    }

    protected abstract IEnumerable<TMatch> Matches(TContext context);

    protected abstract Diagnostic WrongResult(TContext context, IReadOnlyList<TMatch> matches, ResultTrait expected);

    private protected virtual IEnumerable<Diagnostic> Findings(TContext context, IReadOnlyList<TMatch> matches)
    {
        return [];
    }
}
