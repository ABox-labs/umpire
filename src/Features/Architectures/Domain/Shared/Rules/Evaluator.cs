using ABox.Umpire.Architectures.Rules.Traits;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Evaluator<TContext>: RulePart<Evaluator<TContext>> where TContext : IRuleContext
{
    private static readonly DiagnosticDescriptor diagnosticDescriptor = new(
        "UMP016",
        "Nor does not hold",
        "{0} '{1}' must not match {2}, and the rule is '{3}'. Fix: change '{1}' so that it does not match {2}.",
        "Rules",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    protected virtual ResultTrait? Expected => new Required();

    internal virtual object Topic => GetType();

    public IEnumerable<Diagnostic> Findings(TContext context)
    {
        if(!IsJoined)
        {
            return Check(context);
        }
        if(Operation == Operation.Nor)
        {
            return Parts(Operation).Where(evaluator => evaluator.IsMet(context)).Select(evaluator => Finding(context, evaluator));
        }
        if(Operation == Operation.Or && Parts(Operation).Any(evaluator => !evaluator.Findings(context).Any()))
        {
            return [];
        }
        return Parts(Operation).SelectMany(evaluator => evaluator.Findings(context));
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

    internal IEnumerable<Evaluator<TContext>> Binding(TContext context)
    {
        if(!IsJoined)
        {
            return [this];
        }
        if(Operation == Operation.Nor || (Operation == Operation.Or && Parts(Operation).Any(evaluator => evaluator.IsMet(context))))
        {
            return [];
        }
        return Parts(Operation).SelectMany(evaluator => evaluator.Binding(context));
    }

    protected abstract IEnumerable<IRuleContext> Matches(TContext context);

    protected abstract IEnumerable<Diagnostic> Report(TContext context, IReadOnlyList<IRuleContext> matches, ResultTrait expected);

    private protected virtual IEnumerable<Diagnostic> CheckMatches(TContext context, IReadOnlyList<IRuleContext> matches)
    {
        return [];
    }

    private protected virtual bool Meets(TContext context)
    {
        return !Check(context).Any();
    }

    private IEnumerable<Diagnostic> Check(TContext context)
    {
        if(Expected is not ResultTrait expected)
        {
            return [];
        }
        IRuleContext[] matches = Matches(context).ToArray();
        IEnumerable<Diagnostic> findings = CheckMatches(context, matches);
        return expected.Check(matches) ? findings : findings.Concat(Report(context, matches, expected));
    }

    private bool IsMet(TContext context)
    {
        if(!IsJoined)
        {
            return Meets(context);
        }
        return Operation.Holds(Parts(Operation).Select(evaluator => evaluator.IsMet(context)));
    }

    private Diagnostic Finding(TContext context, Evaluator<TContext> evaluator)
    {
        return Diagnostic.Create(diagnosticDescriptor, context.Location, context.ConceptName, context.Name, evaluator.Text, Text);
    }
}
