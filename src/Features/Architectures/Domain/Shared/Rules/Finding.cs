using ABox.Umpire.Architectures.Findings;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Rules;

public sealed record Finding(IRuleContext Subject, Location Location, IReadOnlyList<IRuleContext> Found)
{
    public Finding(IRuleContext subject) : this(subject, subject.Location, [])
    {
    }

    internal IReadOnlyList<FindingLine> Lines
    {
        get; init;
    } = [];

    internal string Matches
    {
        get
        {
            string count = Found.Count > 1 ? $" {Found.Count}" : string.Empty;
            return Found.Count == 0 ? string.Empty : $" Found{count}: {string.Join(", ", Found.Select(context => $"'{context.Name}'").Order(StringComparer.Ordinal))}.";
        }
    }
}
