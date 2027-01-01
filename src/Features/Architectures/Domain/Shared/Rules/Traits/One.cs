namespace ABox.Umpire.Architectures.Rules.Traits;

public sealed record One: ResultTrait
{
    protected override string Words => "exactly one";

    public override bool Check(IReadOnlyList<IRuleContext> matches)
    {
        return matches.Count == 1;
    }
}
