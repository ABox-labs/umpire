using ABox.Umpire.Architectures.Findings;
using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules.Traits;
using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Evaluator<TContext>: RulePart<Evaluator<TContext>> where TContext : IRuleContext
{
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
                    ? $"{WithVerb("must not")} {English.List(objects, "or")}"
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

    private protected string Modal => Predicate.IsNegative || IsNegated ? "must not" : Expected?.Modal ?? "can";

    private protected virtual string Verb => Predicate.Verb;

    private protected virtual string? Target => Type is null ? (IsNegated ? !Trait! : Trait)?.Sentence : Type.Noun("type", Expected?.Determiner) + Filter;

    private protected virtual string Limits => string.Empty;

    private string Object => (SentenceText is null ? Predicate.With(Target, Values) : SentenceText + Filter) + Limits;

    private Type? Type => Arguments.Select(argument => argument.Value).OfType<Type>().FirstOrDefault();

    private FilterTrait? Trait => Arguments.Select(argument => argument.Value).OfType<FilterTrait>().FirstOrDefault();

    private string? Filter => Type is null ? null : Trait?.Clause("type");

    private bool IsNegated => Type is null && Trait?.Operation == Operation.Not;

    private Predicate Predicate => Predicate.Of(Word);

    private string Start => WithVerb(Modal);

    private string Nested => IsJoined ? $"({Sentence})" : Sentence;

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

    private string WithVerb(string modal)
    {
        return SentenceText is null ? $"{modal} {Verb}" : modal;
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
