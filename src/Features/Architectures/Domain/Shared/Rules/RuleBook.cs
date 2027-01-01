using ABox.Umpire.Architectures.Statements;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public sealed class RuleBook
{
    private readonly List<Rule> rules = new();

    internal RuleBook()
    {
    }

    internal TRule Add<TRule>(TRule rule) where TRule : Rule
    {
        rules.Add(rule);
        return rule;
    }

    internal void Complete(ResultTrait defaultResult)
    {
        rules.ForEach(rule => rule.Complete(defaultResult));
    }

    internal void State(StatementWriter statementWriter)
    {
        rules.ForEach(rule => rule.Statement = statementWriter.Write(rule));
    }

    internal void AddParts<TContext>(RuleBook written) where TContext : IRuleContext
    {
        Rule<TContext>[] parts = written.Of<Rule<TContext>>().SelectMany(Parts).ToArray();
        ILookup<object, ConceptRule<TContext>> topics = parts.OfType<ConceptRule<TContext>>().ToLookup(rule => rule.Topic);
        foreach(ConceptRule<TContext> rule in topics.SelectMany(topic => topic))
        {
            rule.SameTopic = topics[rule.Topic];
        }
        rules.AddRange(parts);
    }

    internal IEnumerable<TRule> Of<TRule>() where TRule : Rule
    {
        return rules.OfType<TRule>();
    }

    internal IEnumerable<(TRule Rule, TEvaluator Evaluator)> Stated<TRule, TEvaluator>() where TRule : Rule
    {
        return Of<TRule>().SelectMany(rule => rule.Stated.OfType<TEvaluator>().Select(evaluator => (rule, evaluator)));
    }

    internal IEnumerable<Diagnostic> Check<TContext>(IReadOnlyList<TContext> contexts) where TContext : IRuleContext
    {
        return Of<Rule<TContext>>().SelectMany(rule => rule.Check(contexts));
    }

    private static IEnumerable<Rule<TContext>> Parts<TContext>(Rule<TContext> rule) where TContext : IRuleContext
    {
        foreach(Rule<TContext> part in rule.Split())
        {
            part.Statement = rule.Statement;
            yield return part;
        }
    }
}
