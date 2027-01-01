using ABox.Umpire.Architectures.Rules.Traits;
using ABox.Umpire.Architectures.Symbols;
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

    internal string Sentence
    {
        get
        {
            if(!IsJoined)
            {
                return $"{Start} {Object}";
            }
            Evaluator<TContext>[] parts = Parts(Operation).ToArray();
            bool isShared = parts.All(part => !part.IsJoined && part.Start == Start);
            string[] objects = parts.Select(part => part.Object).ToArray();
            bool isNegative = Modal == "must not";
            if(Operation == Operation.Nor)
            {
                return isShared && !isNegative
                    ? $"must not {Verb} {English.List(objects, "or")}"
                    : $"must meet none of these: {string.Join("; ", parts.Select(part => part.Nested))}";
            }
            if(!isShared)
            {
                return English.List(parts.Select(part => part.Nested).ToArray(), Operation.Name);
            }
            if(!isNegative)
            {
                return $"{Start} {English.List(objects, Operation.Name)}";
            }
            return Operation == Operation.And ? $"{Start} {English.List(objects, "or")}" : $"{Start} both {English.List(objects, "and")}";
        }
    }

    protected virtual string Verb => FirstWord switch
    {
        "are" or "is" => "be",
        "has" => "have",
        "denies" => "use",
        _ => "meet"
    };

    protected virtual string Object => Verb == "meet" ? $"the rule '{Words}'" : Words[FirstWord.Length..].TrimStart();

    private protected virtual string Modal => FirstWord == "denies" ? "must not" : Expected?.Modal ?? "can";

    private protected virtual string PermittedVerb => Verb;

    private string FirstWord => Words.Split(' ')[0];

    private string Start => $"{Modal} {(Modal == "can" ? PermittedVerb : Verb)}";

    private string Nested => IsJoined ? $"({Sentence})" : Sentence;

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
