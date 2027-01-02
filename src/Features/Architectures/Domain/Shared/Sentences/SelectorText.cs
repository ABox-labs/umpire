using ABox.Umpire.Architectures.Map;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Relations.Selectors;
using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Sentences;

internal sealed class SelectorText(TraitText traitText)
{
    public string Write(Selector selector, string noun, string? determiner = null)
    {
        if(!selector.IsJoined)
        {
            return selector.SentenceText is null ? Name(selector, noun, determiner) : selector.SentenceText + Clause(selector, noun);
        }
        if(selector.IsLimited)
        {
            Selector[] limits = selector.Parts(selector.Operation).ToArray();
            return $"{Write(limits[0], noun, determiner)} {string.Join(", ", limits.Skip(1).Select(limit => Write(limit, noun)))}";
        }
        bool isNoun = selector is MemberSelector;
        string[] parts = selector.Parts(selector.Operation).Select(part => Write(part, noun)).ToArray();
        if(selector.Operation == Operation.Nor)
        {
            return $"{(isNoun ? $"a {noun} that is " : string.Empty)}neither {string.Join(" nor ", parts)}";
        }
        return selector.Operation == Operation.And && isNoun ? string.Join(" that is also ", parts) : English.List(parts, selector.Operation.Name);
    }

    public string? Clause(Selector selector, string noun)
    {
        if(selector.IsJoined)
        {
            return selector.IsLimited ? Clause(selector.Left, noun) : null;
        }
        return traitText.Clause((selector as TypeSelector)?.Trait, noun);
    }

    private string Name(Selector selector, string noun, string? determiner)
    {
        string words = English.Modifier(selector.Word);
        return selector switch
        {
            PlacementSelector { Placement.Type: Type type } => English.Count(determiner, $"{type.Noun()} {noun}"),
            MemberSelector member => English.Count(determiner, $"{member.Type.Noun()} {noun}") + Clause(member, noun),
            ExceptSelector except => $"{words} {Write(new OfConceptSelector(except.Type, except.Trait), noun)}",
            ExceptGenericArgumentOfSelector except => $"{words} {Write(new OfConceptSelector(except.Type, except.Trait), "type")}",
            PlaceSelector place when !IsComparison(place) => $"{words} {English.WithArticle(place.Type.Noun())}{Clause(place, noun)}",
            TypeSelector type => $"{words} {type.Type.Noun()}{Clause(type, noun)}",
            _ => words + English.Values(selector.Arguments)
        };
    }

    private static bool IsComparison(PlaceSelector selector)
    {
        return selector.Word.EndsWith("Other", StringComparison.Ordinal) || selector.Word.EndsWith("Same", StringComparison.Ordinal);
    }
}
