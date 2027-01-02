using ABox.Umpire.Architectures.Findings;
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
                return SentenceText ?? Words;
            }
            return Operation == Operation.Not
                ? $"not {Left.Nested}"
                : English.List(Parts(Operation).Select(trait => trait.Nested).ToArray(), Operation.Name);
        }
    }

    protected virtual void WriteFinding(Finding finding)
    {
    }

    private protected override void Write(Finding finding, IRuleContext context)
    {
        WriteFinding(finding);
    }

    private string Nested => !IsJoined || Operation == Operation.Not ? Sentence : $"{(Operation == Operation.And ? "both" : "either")} {Sentence}";
}
