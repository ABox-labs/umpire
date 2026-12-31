using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract class Rule
{
    internal abstract IEnumerable<object> Stated
    {
        get;
    }

    internal abstract void Complete(ResultTrait defaultResult);
}

public abstract class Rule<TContext>: Rule where TContext : IRuleContext
{
    public Evaluator<TContext>? Evaluator
    {
        get; internal set;
    }

    internal virtual string? Subject => null;

    internal override IEnumerable<object> Stated => Evaluator?.Required() ?? [];

    internal IEnumerable<Diagnostic> Check(IEnumerable<TContext> contexts)
    {
        if(Evaluator is null)
        {
            return [];
        }
        return contexts.Where(Covers).Select(Narrow).SelectMany(Evaluator.Findings);
    }

    internal override void Complete(ResultTrait defaultResult)
    {
        Evaluator = Evaluator?.Change(evaluator => evaluator.WithDefault(defaultResult));
    }

    internal IEnumerable<Evaluator<TContext>> Binding(TContext context)
    {
        return Evaluator is not null && Covers(context) ? Evaluator.Binding(context) : [];
    }

    internal virtual IEnumerable<Rule<TContext>> Split()
    {
        return [this];
    }

    internal abstract bool Covers(TContext context);

    private protected virtual TContext Narrow(TContext context)
    {
        return context;
    }
}
