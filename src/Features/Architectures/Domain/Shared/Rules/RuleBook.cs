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

    internal void AddParts<TContext>(RuleBook written) where TContext : IRuleContext
    {
        Rule<TContext>[] parts = written.Of<Rule<TContext>>().SelectMany(rule => rule.Split()).ToArray();
        ILookup<object, ConceptRule<TContext>> topics = parts.OfType<ConceptRule<TContext>>().ToLookup(rule => rule.Topic);
        foreach(ConceptRule<TContext> rule in topics.SelectMany(topic => topic))
        {
            rule.SameTopic = topics[rule.Topic];
        }
        written.rules.Clear();
        written.rules.AddRange(parts);
        rules.AddRange(parts);
    }

    internal IEnumerable<TRule> Of<TRule>() where TRule : Rule
    {
        return rules.OfType<TRule>();
    }

    internal IEnumerable<Diagnostic> Check<TContext>(IReadOnlyList<TContext> contexts) where TContext : IRuleContext
    {
        return Of<Rule<TContext>>().SelectMany(rule => rule.Check(contexts));
    }
}
