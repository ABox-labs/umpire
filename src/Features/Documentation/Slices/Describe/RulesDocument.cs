using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Sentences;

namespace ABox.Umpire.Documentation.Describe;

internal sealed class RulesDocument(string title, Definition definition, ArchitectureOptions architectureOptions)
{
    private readonly SentenceWriter sentenceWriter = new();

    public string Write()
    {
        string[] rules = Rules().ToArray();
        IEnumerable<string> lines = [$"# {title}", .. Section("Concepts", sentenceWriter.Write(definition.Placement, architectureOptions)), .. rules, .. Section("All concepts", Terms(rules).Concat(Defaults()))];
        return string.Join('\n', lines);
    }

    private IEnumerable<string> Rules()
    {
        return definition.Written.Of<Rule>()
            .Where(rule => rule.Subjects.Count > 0)
            .GroupBy(rule => sentenceWriter.Write(rule.Subjects[0]))
            .SelectMany(rules => Section(rules.Key, rules.Select(rule => $"- {sentenceWriter.Write(rule)}")));
    }

    private static IEnumerable<string> Section(string heading, IEnumerable<string> lines)
    {
        string[] content = lines.ToArray();
        return content.Length == 0 ? [] : [string.Empty, $"## {heading}", string.Empty, .. content];
    }

    private static IEnumerable<string> Terms(IReadOnlyList<string> rules)
    {
        if(rules.Any(rule => rule.Contains(" can use ", StringComparison.Ordinal)))
        {
            yield return "- \"Can use\" does not permit a type to expose the other type.";
        }
        if(rules.Any(rule => rule.Contains(" can expose ", StringComparison.Ordinal)))
        {
            yield return "- \"Can expose\" also permits a use.";
        }
    }

    private IEnumerable<string> Defaults()
    {
        yield return "- A concept also has the rules of the concept that it is in, and of each concept after \"which is also\", if its line does not say something else.";
        if(architectureOptions.DefaultUse == Verdict.Allowed)
        {
            yield return "- A type can use all types that no rule limits.";
            yield break;
        }
        yield return "- A type must not use a type of another concept, if no rule permits it.";
        if(architectureOptions.DefaultPassedOnUse == Verdict.Allowed)
        {
            yield return "- A type can also use, but not expose, the types that its permitted types expose.";
        }
    }
}
