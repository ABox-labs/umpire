namespace ABox.Umpire.Architectures.Rules.Traits;

public sealed record Required: ResultTrait
{
    protected override string Words => "at least one";

    public override bool Check(IReadOnlyList<IRuleContext> matches)
    {
        return matches.Count > 0;
    }
}
