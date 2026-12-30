namespace ABox.Umpire.Architectures.Rules;

public sealed class Chain<TEvaluator, TContext> where TEvaluator : Evaluator<TContext> where TContext : IRuleContext
{
    private readonly Rule<TContext> rule;
    private readonly List<(Operation Operation, TEvaluator Evaluator)> links = [];

    internal Chain(Rule<TContext> rule, TEvaluator evaluator)
    {
        this.rule = rule;
        Repeat(Operation.And, evaluator);
    }

    internal TEvaluator Last => links[^1].Evaluator;

    internal Chain<TEvaluator, TContext> Repeat(Operation operation, TEvaluator evaluator)
    {
        links.Add((operation, evaluator));
        return Update();
    }

    internal Chain<TEvaluator, TContext> Change(Func<TEvaluator, TEvaluator> change)
    {
        for(int index = 0; index < links.Count; index++)
        {
            links[index] = (links[index].Operation, change(links[index].Evaluator));
        }
        return Update();
    }

    internal Chain<TEvaluator, TContext> ChangeLast(Func<TEvaluator, TEvaluator> change)
    {
        links[^1] = (links[^1].Operation, change(Last));
        return Update();
    }

    private Chain<TEvaluator, TContext> Update()
    {
        rule.Evaluator = links.Skip(1).Aggregate(Part(links[0].Evaluator), (joined, link) => joined.Join(link.Operation, Part(link.Evaluator)));
        return this;
    }

    private Evaluator<TContext> Part(TEvaluator evaluator)
    {
        return evaluator.For(rule.Subject);
    }
}
