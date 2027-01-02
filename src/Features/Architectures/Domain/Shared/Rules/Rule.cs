using ABox.Umpire.Architectures.Findings;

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

    internal Type? Author
    {
        get; init;
    }

    internal Rule Origin
    {
        get => field ?? this; set;
    }

    internal virtual IReadOnlyList<Type> Subjects => [];

    internal abstract void Complete(ResultTrait defaultResult);
}

public abstract class Rule<TContext>: Rule where TContext : IRuleContext
{
    private Evaluator<TContext>? written;

    public Evaluator<TContext>? Evaluator
    {
        get; internal set;
    }

    internal Evaluator<TContext>? Written => written ?? Evaluator;

    internal override IEnumerable<object> Stated => Evaluator?.Required() ?? [];

    internal IEnumerable<Finding> Check(IEnumerable<TContext> contexts)
    {
        if(Evaluator is null)
        {
            return [];
        }
        return contexts.Where(Covers).Select(Narrow).SelectMany(Evaluator.Findings)
            .GroupBy(finding => finding.Location)
            .Select(findings => Finding.Merge(findings.ToArray()))
            .Select(finding => finding with { Id = Evaluator.Word, Message = $"{Describe(finding.Subject)}.{finding.Matches}", Rule = this, Sources = [.. finding.Sources, .. Parts.Select(part => new FindingSource(part, finding.Subject))] });
    }

    internal override void Complete(ResultTrait defaultResult)
    {
        written = Evaluator;
        Evaluator = Evaluator?.Change(evaluator => evaluator.WithDefault(defaultResult));
    }

    internal virtual IEnumerable<Rule<TContext>> Split()
    {
        return [this];
    }

    internal abstract bool Covers(TContext context);

    private protected virtual IEnumerable<IFindingPart> Parts => [];

    private protected abstract string Describe(IRuleContext subject);

    private protected virtual TContext Narrow(TContext context)
    {
        return context;
    }
}
