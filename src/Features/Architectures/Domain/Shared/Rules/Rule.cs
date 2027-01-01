using ABox.Umpire.Architectures.Symbols;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract class Rule
{
    internal abstract IEnumerable<object> Stated
    {
        get;
    }

    internal abstract string Sentence
    {
        get;
    }

    internal virtual IReadOnlyList<Type> Subjects => [];

    internal abstract void Complete(ResultTrait defaultResult);
}

public abstract class Rule<TContext>: Rule where TContext : IRuleContext
{
    public Evaluator<TContext>? Evaluator
    {
        get; internal set;
    }

    internal override IEnumerable<object> Stated => Evaluator?.Required() ?? [];

    internal IEnumerable<Diagnostic> Check(IEnumerable<TContext> contexts)
    {
        if(Evaluator is null)
        {
            return [];
        }
        return contexts.Where(Covers).Select(Narrow).SelectMany(Evaluator.Findings)
            .GroupBy(finding => finding.Location)
            .Select(findings => findings.First() with { Found = findings.SelectMany(finding => finding.Found).Distinct().ToArray() })
            .Select(finding => Findings.Create(Evaluator.GetType(), finding.Location, finding.Describe(Sentence)));
    }

    internal override void Complete(ResultTrait defaultResult)
    {
        Evaluator = Evaluator?.Change(evaluator => evaluator.WithDefault(defaultResult));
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
