namespace ABox.Umpire.Architectures.Sentences;

internal sealed record Predicate(string Verb, string Rest, bool IsNegative = false)
{
    public static Predicate Of(string step)
    {
        string words = English.Split(step);
        string first = words.Split(' ')[0];
        string rest = words[first.Length..].TrimStart();
        if(first == "denies")
        {
            return new Predicate("use", rest, true);
        }
        return English.Infinitive(first) is string verb ? new Predicate(verb, rest) : new Predicate("have", English.Clause(words));
    }

    public string With(string? target, string values)
    {
        if(target is null || Rest.Length == 0)
        {
            return $"{Rest}{(Rest.Length == 0 ? string.Empty : " ")}{target}".TrimEnd() + values;
        }
        if(Rest.EndsWith(" of", StringComparison.Ordinal))
        {
            return $"{English.WithArticle(Rest)} {target}{values}";
        }
        return Verb == "have" ? $"{target} as {English.WithArticle(Rest)}{values}" : $"{Rest} {target}{values}";
    }
}
