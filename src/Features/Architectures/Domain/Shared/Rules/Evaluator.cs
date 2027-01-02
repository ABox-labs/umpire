using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Rules.Traits;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Evaluator<TContext>: RulePart<Evaluator<TContext>> where TContext : IRuleContext
{
    protected internal virtual ResultTrait? Expected => new Required();

    internal virtual object Topic => GetType();

    internal IEnumerable<Finding> Findings(TContext context)
    {
        if(!IsJoined)
        {
            return Check(context);
        }
        if(Operation == Operation.Nor)
        {
            return Parts(Operation).Any(evaluator => evaluator.IsMet(context)) ? [new Finding(context) { Sources = Parts(Operation).Select(evaluator => new FindingSource(evaluator, context)).ToArray() }] : [];
        }
        Finding[][] findings = Parts(Operation).Select(evaluator => evaluator.Findings(context).ToArray()).ToArray();
        return Operation == Operation.Or && findings.Any(part => part.Length == 0) ? [] : findings.SelectMany(part => part);
    }

    internal virtual Evaluator<TContext> For(Rule<TContext> rule)
    {
        return this;
    }

    internal virtual Evaluator<TContext> WithDefault(ResultTrait defaultResult)
    {
        return this;
    }

    internal virtual IEnumerable<Evaluator<TContext>> Split()
    {
        return [this];
    }

    internal IEnumerable<Evaluator<TContext>> Required()
    {
        if(!IsJoined)
        {
            return [this];
        }
        if(Operation == Operation.Nor)
        {
            return [];
        }
        return Parts(Operation).SelectMany(evaluator => evaluator.Required());
    }

    protected abstract IEnumerable<IRuleContext> Matches(TContext context);

    protected virtual IEnumerable<Finding> Report(TContext context, IReadOnlyList<IRuleContext> matches)
    {
        return [new Finding(context, context.Location, matches.Where(match => !match.Equals(context)).ToArray())];
    }

    protected virtual void WriteFinding(Finding finding, TContext context)
    {
    }

    private protected override void Write(Finding finding, IRuleContext context)
    {
        WriteFinding(finding, (TContext)context);
    }

    private protected virtual IEnumerable<Finding> CheckMatches(TContext context, IReadOnlyList<IRuleContext> matches)
    {
        return [];
    }

    private protected virtual bool Meets(TContext context)
    {
        return !Check(context).Any();
    }

    private IEnumerable<Finding> Check(TContext context)
    {
        if(Expected is not ResultTrait expected)
        {
            return [];
        }
        IRuleContext[] matches = Matches(context).ToArray();
        IEnumerable<Finding> findings = CheckMatches(context, matches);
        return (expected.Check(matches) ? findings : findings.Concat(Report(context, matches)))
            .Select(finding => finding with { Sources = [new FindingSource(this, context)] });
    }

    private bool IsMet(TContext context)
    {
        if(!IsJoined)
        {
            return Meets(context);
        }
        return Operation.Holds(Parts(Operation).Select(evaluator => evaluator.IsMet(context)));
    }
}
