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

    private protected abstract string Described
    {
        get;
    }

    private Evaluator<TContext>? Bound => Evaluator?.Change(evaluator => evaluator.For(this));

    private protected abstract IReadOnlyList<Type> Concepts
    {
        get;
    }

    internal override IEnumerable<Rule<TContext>> Split()
    {
        IEnumerable<Evaluator<TContext>> evaluators = Bound?.Parts(Operation.And) ?? [];
        return evaluators.SelectMany(evaluator => evaluator.Split()).SelectMany(Divide);
    }

    internal override bool Covers(TContext context)
    {
        return Selects(context) && !SameTopic.Any(other => context.Replaces(other.Concepts[0], Concepts[0]) && other.Selects(context));
    }

    private protected override string Describe(IRuleContext subject)
    {
        return $"{Title(subject)} {Bound?.Sentence}";
    }

    private protected abstract string Title(IRuleContext subject);

    private protected abstract bool Selects(TContext context);

    private protected abstract IEnumerable<Rule<TContext>> Divide(Evaluator<TContext> evaluator);
}
