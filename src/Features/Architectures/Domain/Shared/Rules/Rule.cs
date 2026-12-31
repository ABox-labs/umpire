using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract class Rule;

public abstract class Rule<TContext>: Rule where TContext : IRuleContext
{
    public Evaluator<TContext>? Evaluator
    {
        get; internal set;
    }

    internal virtual string? Subject => null;

    internal IEnumerable<Diagnostic> Check(IEnumerable<TContext> contexts)
    {
        if(Evaluator is null)
        {
            return [];
        }
        return contexts.Where(Covers).SelectMany(Evaluator.Findings);
    }

    internal virtual IEnumerable<Rule<TContext>> Split()
    {
        return [this];
    }

    internal abstract bool Covers(TContext context);
}
