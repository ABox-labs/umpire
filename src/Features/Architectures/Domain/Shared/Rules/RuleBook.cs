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

    internal IEnumerable<TRule> Of<TRule>() where TRule : Rule
    {
        return rules.OfType<TRule>();
    }

    internal IEnumerable<Diagnostic> Check<TContext>(IReadOnlyList<TContext> contexts) where TContext : IRuleContext
    {
        return Of<Rule<TContext>>().SelectMany(rule => rule.Check(contexts));
    }
}
