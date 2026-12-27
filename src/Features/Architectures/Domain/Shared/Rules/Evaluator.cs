using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Evaluator<TContext> where TContext : IRuleContext
{
    public virtual string Text => GetType().Name;

    internal virtual bool CoversNested => false;

    public abstract IEnumerable<Diagnostic> Findings(TContext context);

    internal virtual bool IsMet(TContext context)
    {
        return !Findings(context).Any();
    }

    internal virtual Evaluator<TContext> Join(Operation operation, Evaluator<TContext> evaluator)
    {
        return new JoinedEvaluator<TContext>(operation, [this, evaluator]);
    }

    internal virtual IEnumerable<Evaluator<TContext>> Parts()
    {
        return [this];
    }
}
