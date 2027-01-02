using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Findings;

public sealed record Finding(IRuleContext Subject, Location Location, IReadOnlyList<IRuleContext> Found)
{
    public Finding(IRuleContext subject) : this(subject, subject.Location, [])
    {
    }

    public string Id
    {
        get; internal init;
    } = string.Empty;

    public string Message
    {
        get; internal init;
    } = string.Empty;

    public Rule? Rule
    {
        get; internal init;
    }

    internal IReadOnlyList<FindingSource> Sources
    {
        get; init;
    } = [];

    internal IReadOnlyList<FindingLine> Lines
    {
        get; private set;
    } = [];

    internal int Position
    {
        get; set;
    }

    internal string Matches
    {
        get
        {
            string count = Found.Count > 1 ? $" {Found.Count}" : string.Empty;
            return Found.Count == 0 ? string.Empty : $" Found{count}: {string.Join(", ", Found.Select(context => $"'{context.Name}'").Order(StringComparer.Ordinal))}.";
        }
    }

    public void Append(string text)
    {
        Append(text, Position);
    }

    public void Append(string text, int position)
    {
        Write(text, position, false);
    }

    public void Join(string text)
    {
        Join(text, Position);
    }

    public void Join(string text, int position)
    {
        Write(text, position, Lines.Any(line => line.Position == position));
    }

    private void Write(string text, int position, bool isJoined)
    {
        if(!Lines.Any(line => line.Text == text && line.Position == position))
        {
            Lines = [.. Lines, new FindingLine(text, position, isJoined)];
        }
    }

    internal static Finding Merge(IReadOnlyCollection<Finding> findings)
    {
        return findings.First() with
        {
            Found = findings.SelectMany(finding => finding.Found).Distinct().ToArray(),
            Lines = findings.SelectMany(finding => finding.Lines).Distinct().ToArray(),
            Sources = findings.SelectMany(finding => finding.Sources).ToArray()
        };
    }
}
