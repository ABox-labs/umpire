using ABox.Umpire.Architectures.Findings;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Trait<TTrait>: RulePart<TTrait> where TTrait : Trait<TTrait>
{
    protected internal virtual void WriteFinding(Finding finding)
    {
    }
}
