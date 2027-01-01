using ABox.Umpire.Architectures.Symbols;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Trait<TTrait>: RulePart<TTrait> where TTrait : Trait<TTrait>
{
    internal string Sentence
    {
        get
        {
            if(!IsJoined)
            {
                return Words;
            }
            return Operation == Operation.Not
                ? $"not {Left.Nested}"
                : English.List(Parts(Operation).Select(trait => trait.Nested).ToArray(), Operation.Name);
        }
    }

    internal override string Code
    {
        get
        {
            if(!IsJoined)
            {
                return Word;
            }
            return Operation == Operation.Not
                ? $"!{Left.Operand}"
                : string.Join(Operation == Operation.And ? " & " : " | ", Parts(Operation).Select(trait => trait.Operand));
        }
    }

    private string Operand => !IsJoined || Operation == Operation.Not ? Code : $"({Code})";

    private string Nested => !IsJoined || Operation == Operation.Not ? Sentence : $"{(Operation == Operation.And ? "both" : "either")} {Sentence}";
}
