namespace ABox.Umpire.Architectures.Rules.Traits;

public sealed record Optional: ResultTrait
{
    public override bool Check(IReadOnlyList<IRuleContext> matches)
    {
        return true;
    }
}
