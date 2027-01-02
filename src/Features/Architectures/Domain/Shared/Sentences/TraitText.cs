using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using ABox.Umpire.Architectures.Rules.Traits;

namespace ABox.Umpire.Architectures.Sentences;

internal sealed class TraitText
{
    public string Write<TTrait>(Trait<TTrait> trait) where TTrait : Trait<TTrait>
    {
        if(!trait.IsJoined)
        {
            return trait.SentenceText ?? English.Split(trait.Word);
        }
        return trait.Operation == Operation.Not
            ? $"not {Nested(trait.Left)}"
            : English.List(trait.Parts(trait.Operation).Select(Nested).ToArray(), trait.Operation.Name);
    }

    public string? Clause(FilterTrait? trait, string noun)
    {
        if(trait is null)
        {
            return null;
        }
        return noun == "type" ? $" that is {Write(trait)}" : $", for types that are {Write(trait)},";
    }

    public string Modal(ResultTrait? trait)
    {
        return trait switch
        {
            null or Optional => "can",
            { AcceptsMatches: false } => "must not",
            _ => "must"
        };
    }

    public string? Determiner(ResultTrait? trait)
    {
        return trait is null or Required || Modal(trait) != "must" ? null : Write(trait);
    }

    private string Nested<TTrait>(Trait<TTrait> trait) where TTrait : Trait<TTrait>
    {
        return !trait.IsJoined || trait.Operation == Operation.Not ? Write(trait) : $"{(trait.Operation == Operation.And ? "both" : "either")} {Write(trait)}";
    }
}
