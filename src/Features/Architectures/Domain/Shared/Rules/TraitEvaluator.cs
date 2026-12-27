using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract record TraitEvaluator<TContext>(IReadOnlyList<Trait<TContext>> Traits): Evaluator<TContext> where TContext : IRuleContext
{
    public override IEnumerable<Diagnostic> Findings(TContext context)
    {
        return Traits.Where(trait => !trait.Matches(context)).Select(trait => Finding(context, trait));
    }

    private protected abstract Diagnostic Finding(TContext context, Trait<TContext> trait);
}
