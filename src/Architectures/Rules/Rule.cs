using ABox.Umpire.Architectures.Rules.Conditions;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract class Rule;

public abstract class Rule<TContext>: Rule where TContext : IRuleContext
{
    public Condition<TContext>? Condition
    {
        get; private protected set;
    }

    internal IEnumerable<Diagnostic> Check(IEnumerable<TContext> contexts)
    {
        return Condition is null ? [] : contexts.Where(Covers).SelectMany(new Requirement<TContext>(Condition).Check);
    }

    private protected abstract bool Covers(TContext context);
}
