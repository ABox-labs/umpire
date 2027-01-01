using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Rules;

public abstract class ConceptRule<TContext>: Rule<TContext> where TContext : IRuleContext
{
    private protected ConceptRule()
    {
    }

    internal object Topic
    {
        get
        {
            if(Concepts.Count > 1 || Evaluator!.IsJoined)
            {
                return this;
            }
            return Evaluator.Topic;
        }
    }

    internal IEnumerable<ConceptRule<TContext>> SameTopic
    {
        get; set;
    } = [];

    internal override string Sentence => $"{English.Capitalize(Described)} {Bound?.Sentence}.";

    internal override IReadOnlyList<Type> Subjects => Bound is null ? [] : Concepts;

    private protected override string? Written => Evaluator is null ? null : $"{Scope}.{Evaluator.Code}{Evaluator.Last.Ending}";

    private protected abstract string Scope
    {
        get;
    }

    private protected abstract string Described
    {
        get;
    }

    private Evaluator<TContext>? Bound => Evaluator?.Change(evaluator => evaluator.For(this));

    private protected abstract IReadOnlyList<Type> Concepts
    {
        get;
    }

    private protected override string Describe(IRuleContext subject)
    {
        return $"{Title(subject)} {Bound?.Sentence}";
    }

    private protected abstract string Title(IRuleContext subject);

    internal override IEnumerable<Rule<TContext>> Split()
    {
        IEnumerable<Evaluator<TContext>> evaluators = Bound?.Parts(Operation.And) ?? [];
        return evaluators.SelectMany(evaluator => evaluator.Split()).SelectMany(Parts);
    }

    internal override bool Covers(TContext context)
    {
        return Selects(context) && !SameTopic.Any(other => context.Replaces(other.Concepts[0], Concepts[0]) && other.Selects(context));
    }

    private protected abstract bool Selects(TContext context);

    private protected abstract IEnumerable<Rule<TContext>> Parts(Evaluator<TContext> evaluator);
}
