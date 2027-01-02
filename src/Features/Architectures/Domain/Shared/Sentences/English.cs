using System.Text.RegularExpressions;

namespace ABox.Umpire.Architectures.Sentences;

internal static partial class English
{
    public static string Split(string name)
    {
        string words = WordStart().Replace(name, " ").ToLowerInvariant();
        return Same().Replace(Other().Replace(words, "another"), "the same");
    }

    public static string WithArticle(string noun)
    {
        return $"{(VowelSound().IsMatch(noun) ? "an" : "a")} {noun}";
    }

    public static string Count(string? determiner, string noun)
    {
        if(determiner is null)
        {
            return WithArticle(noun);
        }
        return $"{determiner} {noun}{(determiner.EndsWith("one", StringComparison.Ordinal) ? string.Empty : "s")}";
    }

    public static string List(IReadOnlyList<string> items, string word)
    {
        return items.Count == 1 ? items[0] : $"{string.Join(", ", items.SkipLast(1))} {word} {items[^1]}";
    }

    public static string Capitalize(string text)
    {
        return char.ToUpperInvariant(text[0]) + text[1..];
    }

    public static string Values(IEnumerable<KeyValuePair<string, object>> arguments)
    {
        KeyValuePair<string, object>[] all = arguments.ToArray();
        KeyValuePair<string, object>[] values = all.Where(argument => argument.Value is IConvertible).ToArray();
        if(values.Length == 0)
        {
            return string.Empty;
        }
        return values.Length == 1 && !all.Any(argument => argument.Value is Type)
            ? $" {Value(values[0].Value)}"
            : $" ({string.Join(", ", values.Select(value => $"{Split(value.Key)} {Value(value.Value)}"))})";
    }

    private static string Value(object value)
    {
        return value is string ? $"'{value}'" : $"{value}";
    }

    public static string? Infinitive(string verb)
    {
        return verb switch
        {
            "are" or "is" => "be",
            "has" => "have",
            _ when verb.EndsWith("ies", StringComparison.Ordinal) => verb[..^3] + "y",
            _ when EndsWithSound().IsMatch(verb) => verb[..^2],
            _ when verb.EndsWith('s') && !verb.EndsWith("ss", StringComparison.Ordinal) => verb[..^1],
            _ => null
        };
    }

    public static string Clause(string words)
    {
        Match match = NounAndVerb().Match(words);
        return match.Success ? $"{WithArticle(match.Groups["noun"].Value)} that {match.Groups["verb"].Value}" : words;
    }

    public static string Modifier(string step)
    {
        string words = Split(step);
        if(NounAndVerb().IsMatch(words))
        {
            return $"with {Clause(words)}";
        }
        string first = words.Split(' ')[0];
        return words.EndsWith(" of", StringComparison.Ordinal) ? $"{first} {WithArticle(words[(first.Length + 1)..])}" : words;
    }

    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])")]
    private static partial Regex WordStart();

    [GeneratedRegex("^([AEIOaeio]|U[^aeiou][^aeiou])")]
    private static partial Regex VowelSound();

    [GeneratedRegex("(ch|sh|ss|x)es$")]
    private static partial Regex EndsWithSound();

    [GeneratedRegex("^(?<noun>[a-z]+) (?<verb>[a-z]*[^s ]s [a-z]+.*)$")]
    private static partial Regex NounAndVerb();

    [GeneratedRegex(@"\bother\b")]
    private static partial Regex Other();

    [GeneratedRegex(@"\bsame\b")]
    private static partial Regex Same();
}
