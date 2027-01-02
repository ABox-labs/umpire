using ABox.Umpire.Architectures.Findings;

namespace ABox.Umpire.Architectures.Rules;

public abstract record Trait<TTrait>: RulePart<TTrait> where TTrait : Trait<TTrait>
{
    protected virtual void WriteFinding(Finding finding)
    {
    }

    private protected override void Write(Finding finding, IRuleContext context)
    {
        WriteFinding(finding);
    }
}
