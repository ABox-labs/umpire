using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Evaluator<TContext> where TContext : IRuleContext
{
    public abstract IEnumerable<Diagnostic> Findings(TContext context);
}
