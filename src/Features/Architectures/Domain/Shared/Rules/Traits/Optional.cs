namespace ABox.Umpire.Architectures.Rules.Traits;

public sealed record Optional: ResultTrait
{
    protected internal override string Modal => "can";

    public override bool Check(IReadOnlyList<IRuleContext> matches)
    {
        return true;
    }
}
