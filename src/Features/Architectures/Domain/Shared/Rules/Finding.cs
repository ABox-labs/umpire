using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public sealed record Finding(IRuleContext Subject, Location Location, IReadOnlyList<IRuleContext> Found)
{
    public Finding(IRuleContext subject) : this(subject, subject.Location, [])
    {
    }

    internal string Describe(string sentence)
    {
        string found = Found.Count == 0 ? string.Empty : $" Found: {string.Join(", ", Found.Select(context => context.Title).Order(StringComparer.Ordinal))}.";
        return $"{Subject.Title} breaks the rule: {sentence}{found}";
    }
}
