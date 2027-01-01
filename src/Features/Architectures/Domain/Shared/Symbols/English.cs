using System.Text.RegularExpressions;

namespace ABox.Umpire.Architectures.Symbols;

internal static partial class English
{
    public static string Split(string name)
    {
        return WordStart().Replace(name, " ").ToLowerInvariant();
    }

    public static string WithArticle(string noun)
    {
        return $"{(VowelSound().IsMatch(noun) ? "an" : "a")} {noun}";
    }

    public static string List(IReadOnlyList<string> items, string word)
    {
        return items.Count == 1 ? items[0] : $"{string.Join(", ", items.SkipLast(1))} {word} {items[^1]}";
    }

    public static string Capitalize(string text)
    {
        return char.ToUpperInvariant(text[0]) + text[1..];
    }

    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])")]
    private static partial Regex WordStart();

    [GeneratedRegex("^([AEIOaeio]|U[^aeiou][^aeiou])")]
    private static partial Regex VowelSound();
}
