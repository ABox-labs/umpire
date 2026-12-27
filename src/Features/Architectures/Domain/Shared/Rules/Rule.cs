using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract class Rule;

public abstract class Rule<TContext>: Rule where TContext : IRuleContext
{
    public Evaluator<TContext>? Evaluator
    {
        get; private protected set;
    }

    internal IEnumerable<Diagnostic> Check(IEnumerable<TContext> contexts)
    {
        if(Evaluator is null)
        {
            return [];
        }
        return contexts.Where(Covers).SelectMany(Evaluator.Findings);
    }

    private protected abstract bool Covers(TContext context);
}
